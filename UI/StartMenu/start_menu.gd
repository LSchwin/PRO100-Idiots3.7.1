extends Control


func _ready() -> void:
	$Buttons.activate()
	update_stats()

@onready var stats: RichTextLabel = $Stats
func update_stats() -> void:
	stats.text = "Max Health: " + str(GameCS.MaxHealth)
	stats.text += "\nHealth: " + str(GameCS.Health)
	stats.text += "\nChips: " + str(GameCS.Money)
	stats.text += "\nCards: " + str(GameCS.GetDeck().size() + GameCS.GetHand().size())

func _on_btn_start_pressed() -> void:
	Scenes.swap("Manor Level", 0.5, 1.0)

func _on_btn_reset_pressed() -> void:
	GameCS.ResetStats()
	update_stats()

func _on_btn_back_to_menu_pressed() -> void:
	Scenes.swap("Main Menu")
