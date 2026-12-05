extends Sprite2D

@export var pickup: CharacterBody2D
const SPRITES: Dictionary[int, Array] = {
	 1: [preload("uid://b5022d7lf84as"),preload("uid://bkglgr5wjd4d5")],
	 5: [preload("uid://b5022d7lf84as"),preload("uid://bkglgr5wjd4d5")],
	25: [preload("uid://dk51gvedgb15o"),preload("uid://e1m5o4r0dhdv")],
	50: [preload("uid://djdeaw52m60wp"),preload("uid://b2pxpbwjs0pu")],
}

@export var character_body: CharacterBody2D

func _physics_process(_delta: float) -> void:
	if character_body.is_on_floor():
		texture = SPRITES.get(pickup.Chips)[1]
	else:
		texture = SPRITES.get(pickup.Chips)[0]
