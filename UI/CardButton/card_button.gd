@tool class_name CardButton extends UIButton


@export var card: CardResource

@onready var icon: Sprite2D = $Icon
@onready var description_label: RichTextLabel = $DescriptionLabel
@onready var description_background: ColorRect = $DescriptionBackground
@onready var name_label: RichTextLabel = $NameLabel

@onready var type_icon: Sprite2D = $TypeIcon
const ICON_DIAMOND = preload("uid://c3jrittixtmns")
const ICON_HEART = preload("uid://bgb08urjy8ey2")
const ICON_SPADE = preload("uid://hvd1ppfw2r1f")

const COLOR_ACTIVE_PASSIVE       := Color("905b0c")
const COLOR_ACTIVE_PASSIVE_HOVER := Color("c57209")
const COLOR_ACTIVE               := Color("454555")
const COLOR_ACTIVE_HOVER         := Color("5a506a")
const COLOR_PASSIVE              := Color("752320")
const COLOR_PASSIVE_HOVER        := Color("a52920")

var target_position := Vector2.ZERO
var movement_tween: Tween
var holder: Node2D


func _ready() -> void:
	super._ready()

func _process(delta: float) -> void:
	super._process(delta)
	if Engine.is_editor_hint(): return
	if not is_hovered and (!movement_tween or not movement_tween.is_running()):
		movement_tween = null
		var pos := target_position
		if holder: pos += holder.global_position
		global_position = LerpHelper.lv2(self.global_position, pos, 16.0, delta)
	description_background.color = background.color - Color(0.2, 0.15, 0.15, 0.0)

func refresh() -> void:
	super.refresh()
	if not Engine.is_editor_hint() and not card: 
		push_error(str(get_path()) + " does not have a card attached!")
		return
	if Engine.is_editor_hint():
		if card:
			card = null
			push_warning("Do not attach a card to this scene!")
		return
	
	name_label.text = card.Name
	icon.texture = card.Texture
	description_label.text = card.Description
	background.size -= Vector2(4,4)
	background.position += Vector2(2,2)
	
	if card.Action and card.PassiveAction: # Both Active & Passive Action
		color_default = COLOR_ACTIVE_PASSIVE
		color_hover = COLOR_ACTIVE_PASSIVE_HOVER
		type_icon.texture = ICON_DIAMOND
	elif card.Action: # Just Active
		color_default = COLOR_ACTIVE
		color_hover = COLOR_ACTIVE_HOVER
		type_icon.texture = ICON_SPADE
	else: # Just Passives
		color_default = COLOR_PASSIVE
		color_hover = COLOR_PASSIVE_HOVER
		type_icon.texture = ICON_HEART
	background.color = color_default
	
	refresh_action()

func refresh_action() -> void:
	if card.Action != null:
		if is_hovered:
			background.set_instance_shader_parameter("alpha_mult", 1.0)
		else:
			background.set_instance_shader_parameter("alpha_mult", 0.2)
	else:
		background.set_instance_shader_parameter("alpha_mult", 0.0)

signal pressed_card(card: CardButton)
func press() -> void:
	super.press()
	pressed_card.emit(self)

var scale_tween: Tween
func hover() -> void:
	super.hover()
	z_index = 1
	refresh_action()
	if scale_tween: scale_tween.kill()
	scale_tween = create_tween()
	scale_tween.tween_property(self, "scale", Vector2(DeckLayer.CARDS_HOVERED_SCALE,DeckLayer.CARDS_HOVERED_SCALE), 0.2)

func unhover() -> void:
	super.unhover()
	z_index = 0
	refresh_action()
	if scale_tween: scale_tween.kill()
	scale_tween = create_tween()
	scale_tween.tween_property(self, "scale", Vector2(DeckLayer.CARDS_UNHOVERED_SCALE,DeckLayer.CARDS_UNHOVERED_SCALE), 0.2)
