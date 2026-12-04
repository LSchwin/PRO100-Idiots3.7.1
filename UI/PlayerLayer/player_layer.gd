class_name PlayerLayer extends CanvasLayer

@onready var bar_health_lag: TextureProgressBar = $BarHealthLag
@onready var bar_health: TextureProgressBar = $BarHealth
@onready var label_health: RichTextLabel = $LabelHealth
@onready var label_money: RichTextLabel = $LabelMoney


func _ready() -> void:
	for cc in card_cooldowns:
		cc.set_card(null)
	await get_tree().process_frame
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = GameCS.Health
	bar_health_lag.value = GameCS.Health
	
	GameCS.Player.CardSelected.connect(_on_card_selected)
	GameCS.CardMovedToHand.connect(_on_card_moved_to_hand)
	GameCS.Player.CardUsed.connect(_on_player_card_used)
	_on_card_selected(1)
	_on_card_moved_to_hand(null)

func _process(delta: float) -> void:
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = LerpHelper.lf(bar_health.value, GameCS.Health, 32.0, delta)
	bar_health_lag.value = LerpHelper.lf(bar_health_lag.value, GameCS.Health, 8.0, delta)
	label_health.text = str(GameCS.Health) + " / " + str(GameCS.MaxHealth)
	
	label_money.text = str(GameCS.Money)


@onready var card_cooldowns: Array[Sprite2DCardCooldown] = [$CardCooldown0, $CardCooldown1, $CardCooldown2]
func _on_player_card_used(card: CardResource) -> void:
	var index: int = GameCS.GetHand().find(card)
	card_cooldowns[index].start_cooldown()

func _on_card_moved_to_hand(_card: CardResource) -> void:
	for card in GameCS.GetHand():
		card_cooldowns[GameCS.GetHand().find(card)].set_card(card)

func _on_card_selected(index: int) -> void:
	index -= 1
	for i in range(card_cooldowns.size()):
		if i == index:
			card_cooldowns[i].modulate.a = 1.0
		else:
			card_cooldowns[i].modulate.a = 0.5
			
