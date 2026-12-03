class_name PlayerLayer extends CanvasLayer

@onready var bar_health_lag: TextureProgressBar = $BarHealthLag
@onready var bar_health: TextureProgressBar = $BarHealth
@onready var label_health: RichTextLabel = $LabelHealth
@onready var label_money: RichTextLabel = $LabelMoney
@onready var card_0: Sprite2D = $Card0
@onready var card_1: Sprite2D = $Card1
@onready var card_2: Sprite2D = $Card2


func _ready() -> void:
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = GameCS.Health
	bar_health_lag.value = GameCS.Health

func _process(delta: float) -> void:
	bar_health.max_value = GameCS.MaxHealth
	bar_health_lag.max_value = GameCS.MaxHealth
	bar_health.value = LerpHelper.lf(bar_health.value, GameCS.Health, 32.0, delta)
	bar_health_lag.value = LerpHelper.lf(bar_health_lag.value, GameCS.Health, 8.0, delta)
	label_health.text = str(GameCS.Health) + " / " + str(GameCS.MaxHealth)
	
	label_money.text = str(GameCS.Money)
