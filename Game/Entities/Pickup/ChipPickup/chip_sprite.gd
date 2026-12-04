extends Sprite2D

const CHIP = preload("uid://bq2tjqfvbfp66")
const CHIP_FLAT = preload("uid://v46e445efr86")

@export var character_body: CharacterBody2D

func _physics_process(_delta: float) -> void:
	if character_body.is_on_floor():
		texture = CHIP_FLAT
	else:
		texture = CHIP
