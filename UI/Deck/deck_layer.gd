class_name DeckLayer extends CanvasLayer


const CARDS_PER_ROW := 11
const CARDS_UNHOVERED_SCALE := 0.5
const CARDS_HOVERED_SCALE := 1.0
@onready var card_spawn_point: Node2D = $CanvasGroup/CardSpawnPoint
@onready var deck_anchor: Node2D = $CanvasGroup/DeckHolder/DeckAnchor
@onready var hand_holder: Node2D = $CanvasGroup/HandHolder

func _ready() -> void:
	for child in self.get_children():
		if child is Node2D or Control:
			$CanvasGroup.self_modulate.a = 0.0

func _process(delta: float) -> void:
	if closing or opening: return
	deck_anchor.position.y = LerpHelper.lf(deck_anchor.position.y, -current_row * 32.0, 16.0, delta)
	
	if selected_card: return
	if deck_buttons.size() > 1:
		if Input.is_action_just_pressed("menu_up"):
			var row := current_row - 1
			if row < 0:
				row = deck_buttons.size()-1
			select_row(row)
		elif Input.is_action_just_pressed("menu_down"):
			var row := current_row + 1
			if row >= deck_buttons.size():
				row = 0
			select_row(row)
	if Input.is_action_just_pressed("knife_attack") and not calling_card:
		if GameCS.hand.size() > 0:
			var card: CardResource = GameCS.hand[GameCS.hand.size()-1]
			GameCS.RemoveFromHand(card)
			GameCS.CardMovedToHand.emit(null)
			open(false, 0.0)


var fade_tween: Tween
var opening := false
func open(_calling_card := false, time_mult := 1.0) -> void:
	opening = true
	deck_buttons = [[]]
	hand_buttons = []
	for child in deck_anchor.get_children():
		child.queue_free()
	for child in hand_holder.get_children():
		child.queue_free()
	
	calling_card = _calling_card
	if fade_tween: fade_tween.kill()
	fade_tween = create_tween()
	fade_tween.tween_property($CanvasGroup, "self_modulate:a", 1.0, 0.15 * time_mult)
	fade_tween.parallel().tween_property($CanvasGroup/Top, "position:y", 0, 0.15 * time_mult).from(-64)
	fade_tween.parallel().tween_property($CanvasGroup/Bottom, "position:y", 324.0, 0.15 * time_mult).from(368+108)
	if not calling_card:
		await spawn_cards(GameCS.deck, GameCS.hand)
	else:
		$LabelControls.text = "Select a card to leave behind, and then escape!"
		var deck: Array = GameCS.deck
		var hand: Array = GameCS.hand
		deck.append_array(hand)
		await spawn_entire_deck(deck)
	opening = false
	select_row()

var closing := false
func close() -> void:
	calling_card = false
	if closing: return
	closing = true
	for row in deck_buttons:
		for btn in row:
			btn.unhover()
	Selector.disable()
	if fade_tween: fade_tween.kill()
	fade_tween = create_tween()
	fade_tween.tween_property($CanvasGroup, "self_modulate:a", 0.0, 0.15)
	fade_tween.parallel().tween_property($CanvasGroup/Top, "position:y", -64, 0.15)
	fade_tween.parallel().tween_property($CanvasGroup/Bottom, "position:y", 324.0+108, 0.15)
	await fade_tween.finished
	queue_free()


#region Spawning & Placing
func spawn_cards(deck: Array, hand: Array, time_mult := 1.0) -> Signal:
	var i := 0
	var x := 0
	var y := 0
	for card in deck:
		# Setup
		var card_button: CardButton = preload("uid://dhfrl882fskvf").instantiate()
		card_button.card = card
		card_button.scale *= 0.5
		card_button.z_index = deck.size() - i
		deck_anchor.add_child(card_button)
		card_button.name = "CB_Deck_"+card.Name+"0"
		# Signals
		setup_deck_card(card_button)
		card_button.hovered_self.connect(card_hovered)
		# Placement
		card_button.global_position = card_spawn_point.global_position - card_button.size / 2.0
		var target_position := Vector2(32, 69)
		if x >= CARDS_PER_ROW:
			deck_buttons.append([])
			x = 0
			y += 1
		target_position += Vector2(x * 64, y * 32)
		place_card(card_button, target_position, i * 0.01 * time_mult, 0.2 * time_mult)
		x += 1
		i += 1
		deck_buttons[y].append(card_button)
	x = 0
	for card in hand:
		var card_button: CardButton = preload("uid://dhfrl882fskvf").instantiate()
		card_button.card = card
		card_button.scale *= 0.5
		hand_holder.add_child(card_button)
		var target_position := hand_holder.global_position + Vector2(x * 200, 0) + card_button.get_minimum_size() / -2.0
		card_button.target_position = target_position
		card_button.global_position = target_position
		card_button.name = "CB_Hand_"+card.Name+"0"
		setup_hand_card(card_button)
		card_button.hovered_self.connect(card_hovered)
		hand_buttons.append(card_button)
		x += 1
	return Delays.wait(i*0.01 + 0.2 * time_mult)

func setup_deck_card(card: CardButton) -> void:
	if card.pressed_card.is_connected(swap_card): card.pressed_card.disconnect(swap_card)
	card.pressed_card.connect(card_selected)
	card.holder = deck_anchor

func setup_hand_card(card: CardButton) -> void:
	if card.pressed_card.is_connected(card_selected): card.pressed_card.disconnect(card_selected)
	card.pressed_card.connect(swap_card)
	card.holder = null

func place_card(card_button: CardButton, target_position: Vector2, delay := 0.0, time := 0.2) -> void:
	if delay > 0.0:
		await Delays.wait(delay)
	card_button.target_position = target_position
	if card_button.movement_tween: card_button.movement_tween.kill()
	if time > 0.0:
		card_button.movement_tween = create_tween()
		card_button.movement_tween.tween_property(card_button, "global_position", target_position, time).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_OUT)
		await card_button.movement_tween.finished
	else:
		card_button.global_position = target_position
	card_button.z_index = 0
#endregion spawning & placing


#region Selecting & Swapping
var hovered_card: CardButton
var current_row := 0
var deck_buttons: Array[Array] = [[]]
var hand_buttons: Array
var selected_card: CardButton

func select_row(row := current_row) -> void:
	if deck_buttons.size() <= 0 or deck_buttons[0].size() <= 0: return
	current_row = row
	if deck_buttons[current_row].size() <= 0:
		deck_buttons.remove_at(current_row)
		current_row -= 1
	var current_column: int = 0
	for column in deck_buttons:
		if column.has(hovered_card):
			current_column = column.find(hovered_card)
	if current_column >= deck_buttons[current_row].size(): current_column = deck_buttons[current_row].size()-1
	Selector.set_buttons(deck_buttons[current_row], false, current_column)

func card_hovered(button: UIButton) -> void:
	hovered_card = button

func card_selected(card_button: CardButton) -> void:
	if calling_card:
		Selector.disable()
		if GameCS.hand.has(card_button.card): GameCS.RemoveFromHand(card_button.card)
		GameCS.RemoveFromDeck(card_button.card)
		close()
		return
	
	if card_button.card.Action == null: return
	if GameCS.hand.has(card_button.card): return
	
	if hand_buttons.size() < 3:
		Selector.disable()
		card_button.unhover()
		card_button.reparent(hand_holder)
		var target_position := hand_holder.global_position + Vector2(hand_buttons.size() * 200, 0) + card_button.get_minimum_size() / -2.0
		card_button.target_position = target_position
		card_button.name = "CB_Hand_"+card_button.card.Name+"0"
		setup_hand_card(card_button)
		deck_buttons[current_row].erase(card_button)
		hand_buttons.append(card_button)
		GameCS.MoveToHand(card_button.card)
		GameCS.RemoveFromDeck(card_button.card)
		select_row()
	else:
		selected_card = card_button
		Selector.set_buttons(hand_buttons, false)

func swap_card(hand_button: CardButton, deck_button: CardButton = selected_card) -> void:
	GameCS.SwapCard(hand_button.card, deck_button.card)
	Selector.disable()
	selected_card = null
	
	# Scene Tree
	deck_button.unhover()
	hand_button.unhover()
	var deck_button_index := deck_button.get_index()
	var hand_button_index := hand_button.get_index()
	deck_button.reparent(hand_holder)
	hand_holder.move_child(deck_button, hand_button_index)
	
	# Positioning
	var deck_button_position := deck_button.target_position 
	var hand_button_position := hand_button.target_position
	deck_button.target_position = hand_button_position
	hand_button.target_position = deck_button_position
	
	# Array
	deck_buttons[current_row][deck_buttons[current_row].find(deck_button)] = hand_button
	hand_buttons[hand_buttons.find(hand_button)] = deck_button
	
	# Signal adjustmnet
	setup_deck_card(hand_button)
	setup_hand_card(deck_button)
	
	await Delays.wait(0.2)
	hand_button.reparent(deck_anchor)
	deck_anchor.move_child(hand_button, deck_button_index)
	select_row()
#endregion selecting & swapping


var calling_card := false

func spawn_entire_deck(cards: Array) -> Signal:
	var i := 0
	var x := 0
	var y := 0
	for card in cards:
		# Setup
		var card_button: CardButton = preload("uid://dhfrl882fskvf").instantiate()
		card_button.card = card
		card_button.scale *= 0.5
		card_button.z_index = cards.size() - i
		deck_anchor.add_child(card_button)
		card_button.name = "CB_Deck_"+card.Name+"0"
		# Signals
		setup_deck_card(card_button)
		card_button.hovered_self.connect(card_hovered)
		# Placement
		card_button.global_position = card_spawn_point.global_position - card_button.size / 2.0
		var target_position := Vector2(32, 69)
		if x >= CARDS_PER_ROW:
			deck_buttons.append([])
			x = 0
			y += 1
		target_position += Vector2(x * 64, y * 32)
		place_card(card_button, target_position, i * 0.01, 0.2)
		x += 1
		i += 1
		deck_buttons[y].append(card_button)
	x = 0
	return Delays.wait(i*0.01 + 0.2)
