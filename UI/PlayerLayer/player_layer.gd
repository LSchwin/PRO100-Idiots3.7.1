class_name PlayerLayer extends CanvasLayer

@export var player: Player
@onready var owie: TextureRect = $Owie
@onready var bar_health_lag: TextureProgressBar = $BarHealthLag
@onready var bar_health: TextureProgressBar = $BarHealth
@onready var label_health: RichTextLabel = $LabelHealth
@onready var label_money: RichTextLabel = $LabelMoney
@onready var card_tick: Sprite2D = $CardTick


func _ready() -> void:
	for cc in card_cooldowns:
		cc.set_card(null)
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = GameCS.Health
	bar_health_lag.value = GameCS.Health
	
	player.CardSelected.connect(_on_card_selected)
	GameCS.CardMovedToHand.connect(_on_card_moved_to_hand)
	if not player.CardUsed.is_connected(_on_player_card_used):
		player.CardUsed.connect(_on_player_card_used)
	_on_card_selected(1)
	_on_card_moved_to_hand(null)

func _process(delta: float) -> void:
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = LerpHelper.lf(bar_health.value, GameCS.Health, 32.0, delta)
	bar_health_lag.value = LerpHelper.lf(bar_health_lag.value, GameCS.Health, 8.0, delta)
	label_health.text = str(GameCS.Health) + " / " + str(GameCS.MaxHealth)
	owie.modulate.a = bar_health_lag.value - bar_health.value
	
	label_money.text = str(GameCS.Money)
	card_tick.global_position.y = LerpHelper.lf(card_tick.global_position.y, card_cooldowns[card_selected].global_position.y, 32.0, delta)


@onready var card_cooldowns: Array[Sprite2DCardCooldown] = [$CardCooldown0, $CardCooldown1, $CardCooldown2]
func _on_player_card_used(card: CardResource) -> void:
	var index: int = GameCS.GetHand().find(card)
	card_cooldowns[index].start_cooldown()

func _on_card_moved_to_hand(_card: CardResource) -> void:
	if _card == null:
		for cd in card_cooldowns:
			var card := cd.card
			if not GameCS.GetHand().has(card):
				cd.set_card(null)
	else:
		for card in GameCS.GetHand():
			card_cooldowns[GameCS.GetHand().find(card)].set_card(card)

var card_selected: int = 0
func _on_card_selected(index: int) -> void:
	index -= 1
	card_selected = index
	for i in range(card_cooldowns.size()):
		if i == index:
			card_cooldowns[i].modulate.a = 1.0
		else:
			card_cooldowns[i].modulate.a = 0.5
			
