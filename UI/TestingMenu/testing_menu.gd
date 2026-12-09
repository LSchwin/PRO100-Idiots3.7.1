extends Control


func _ready() -> void:
	$Buttons.activate()


func _on_back_to_main_menu_pressed() -> void:
	Scenes.swap("Main Menu")

func _on_btn_ui_testing_pressed() -> void:
	# TESTING Remove later.
	const TEST_CARD_0 := preload("uid://cibfkthvglfax")
	const TEST_CARD_1 := preload("uid://d1hdj7c0phhqv")
	for i in range(10):
		if randi_range(0, 1) == 1: GameCS.AddToDeck(TEST_CARD_0)
		else:                      GameCS.AddToDeck(TEST_CARD_1)
		i += 1
	GameCS.MoveToHand(preload("uid://kxen5jasll2d"))
	GameCS.AddToDeck(preload("uid://csw812i0ufjnr"))
	GameCS.AddToDeck(preload("uid://b20akkabfe0ti"))
	# TESTING Ends here.
	Scenes.swap("Deck Layer")

func _on_btn_test_level_pressed() -> void:
	Scenes.swap("Test Level")

func _on_btn_movement_test_room_pressed() -> void:
	Scenes.swap("Movement Test Room")

func _on_btn_level_test_pressed() -> void:
	Scenes.swap("Base Level")

func _on_btn_enemy_test_pressed() -> void:
	Scenes.swap("Enemy Test")


func _on_btn_wallbounce_pressed() -> void:
	Scenes.swap("Wallbounce Investigation Level")
