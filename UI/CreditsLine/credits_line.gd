@tool 
extends UIButton

@onready var anim: AnimationPlayer = $AnimationPlayer


func refresh() -> void:
	super()
	label.global_position.x += 24
	
func _process_hovered():
	anim.stop()
	anim.play("hovered")
	
func _process_unhovered():
	anim.stop()
