extends AnimatedSprite2D


func _ready() -> void:
	_on_animation_finished()
	_start_animation()

func _start_animation() -> void:
	await Delays.wait(randf_range(0.25, 1.75))
	position = Vector2(randf_range(-3, 3), randf_range(-3, 3))
	show()
	play("default")

func _on_animation_finished() -> void:
	hide()
	_start_animation()
