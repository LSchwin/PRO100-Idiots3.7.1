extends Node2D


func _ready() -> void:
	$Buttons.activate()


func _on_btn_menu_pressed() -> void:
	Scenes.swap("Main Menu", 0.1, 0.1)
