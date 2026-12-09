extends Control


func _ready() -> void:
	for button: UIButton in $Buttons.buttons:
		button.modulate.a = 0.0
	
	$Title.offset_transform_scale = Vector2.ZERO
	var tween := create_tween()
	tween.tween_property($Title, "offset_transform_scale:x", 1, 1.0).set_trans(Tween.TRANS_BOUNCE).set_ease(Tween.EASE_OUT)
	tween.parallel().tween_property($Title, "offset_transform_scale:y", 1, 0.85).set_trans(Tween.TRANS_ELASTIC).set_ease(Tween.EASE_OUT)
	await tween.finished
	
	tween = create_tween()
	tween.set_parallel()
	for button: UIButton in $Buttons.buttons:
		tween.tween_property(button, "modulate:a", 1.0, 0.35)
	$Buttons.activate()


func _on_btn_start_pressed() -> void:
	Scenes.swap("Start Menu")

func _on_btn_settings_pressed() -> void:
	Scenes.swap("Settings")

func _on_btn_credits_pressed() -> void:
	Scenes.swap("Credits")

func _on_btn_quit_pressed() -> void:
	Persistent.save_settings()
	Selector.disable()
	Scenes.fade_out()
	get_tree().quit()
