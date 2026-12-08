class_name Sprite2DCardCooldown extends Sprite2D

@onready var progress_bar: TextureProgressBar = $ProgressBar
@onready var timer: Timer = $Timer

var card: CardResource


func _process(_delta: float) -> void:
	progress_bar.value = timer.time_left


func set_card(_card: CardResource) -> void:
	card = _card
	if not card: 
		hide()
		return
	
	show()
	texture = card.Texture

func start_cooldown() -> void:
	if not card: return
	timer.start(card.BaseCooldown * GameCS.GetCardCooldownMod())
	progress_bar.max_value = card.BaseCooldown
	progress_bar.step = progress_bar.max_value / 16.0
