extends AnimatedSprite2D


@export var dist := 3

func _ready() -> void:
	_on_animation_finished()

func _start_animation() -> void:
	await Delays.wait(randf_range(0.25, 1.75))
	position = Vector2(randf_range(-dist, dist), randf_range(-dist, dist))
	show()
	play("default")

func _on_animation_finished() -> void:
	hide()
	_start_animation()
