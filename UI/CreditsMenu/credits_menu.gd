extends Node2D


func _ready() -> void:
	$Buttons.activate()


func _on_btn_menu_pressed() -> void:
	Scenes.swap("Main Menu", 0.1, 0.1)


func _on_credits_l_schwin_pressed() -> void:
	OS.shell_open("https://lschwin.itch.io/")

func _on_credits_soup_pressed() -> void:
	OS.shell_open("https://rivernotgenerated.itch.io/")

func _on_credits_catjug_pressed() -> void:
	OS.shell_open("https://eris-exhausted.itch.io/")

func _on_credits_bnhrl_pressed() -> void:
	OS.shell_open("https://bnhrl.itch.io/")

func _on_credits_cellulizer_pressed() -> void:
	OS.shell_open("https://itch.io/profile/chiefcuptain")
