extends CanvasLayer


@onready var sprite: AnimatedSprite2D = $Sprite

var current: int = 0
var buttons: Array = []
var vertical := true
var woken_up := false


func _process(delta: float) -> void:
	if buttons.size() <= 0:
		hide()
	else:
		show()
		_process_selecting(delta)

func _process_selecting(delta: float) -> void:
	var prev := current
	var current_button: Variant = buttons[current]
	if !current_button:
		buttons = []
		return
	var target_position: Vector2 = current_button.get_selector_placement()
	sprite.global_position = LerpHelper.lv2(sprite.global_position, target_position, 24.0, delta)
	sprite.scale = LerpHelper.lv2(sprite.scale, current_button.scale, 24.0, delta)
	
	# Moving selector
	var up := "menu_up"
	var down := "menu_down"
	if not vertical:
		up = "menu_left"
		down = "menu_right"
	if Input.is_action_just_pressed(up):
		current -= 1
	elif Input.is_action_just_pressed(down):
		current += 1
	if current < 0:
		current = buttons.size()-1
	elif current >= buttons.size():
		current = 0
	
	# Hovering
	if current != prev:
		buttons[prev].unhover()
		buttons[current].hover()
		get_node("BlipSound").play()
	elif not current_button.is_hovered:
		current_button.hover()
	
	# Pressing
	if Input.is_action_just_pressed("menu_press"):
		current_button.press()
		sprite.global_position = target_position - Vector2(8, 0)


func set_buttons(b: Array, v := true, _current := 0) -> void:
	if buttons.size() >= 1:
		if buttons.get(current):
			var current_button: UIButton = buttons.get(current)
			if current_button: current_button.unhover()
	current = _current
	buttons = b
	vertical = v
	if not woken_up:
		sprite.global_position = buttons[current].get_selector_placement()
		woken_up = true

func disable() -> void:
	woken_up = false
	buttons = []

func is_active() -> bool:
	if buttons != []: return true
	return false
