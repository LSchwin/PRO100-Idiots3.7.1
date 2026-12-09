class_name WorldCameraClass extends Camera2D


func _ready() -> void:
	reset()

func _process(delta: float) -> void:
	_process_camera_shake(delta)
	_process_following(delta)
	#_process_looking(delta)


#region Screenshake
@export var mult_inner := 150.0
@export var mult_outer := 25.0
var shake := 0.0
var _shake: Vector2

static var noise_x := FastNoiseLite.new()
static var noise_y := FastNoiseLite.new()
func randomize_shake() -> void:
	noise_x.seed = randi()
	noise_y.seed = randi()

func _process_camera_shake(delta: float) -> void:
	if not Persistent.get_setting("screenshake"):
		shake = 0.0
		_shake = Vector2.ZERO
		offset.x = 0.0
		offset.y = 0.0
		return
	
	if shake <= 0.001:
		shake = 0.0
		offset = LerpHelper.lv2(offset, Vector2.ZERO, 8.0, delta)
	else:
		shake = LerpHelper.lf(shake, 0.0, 8.0, delta)
		_shake.x = noise_x.get_noise_1d(shake * mult_inner) * mult_outer
		_shake.y = noise_y.get_noise_1d(shake * mult_inner) * mult_outer
		offset.x = _shake.x + looking.x
		offset.y = _shake.y + looking.y

func add_shake(amount := 1.5) -> void:
	if not Persistent.get_setting("screenshake"): return
	randomize_shake()
	shake += amount
#endregion screenshake


#region Targetting/Follow
var target: Node
var follow_progress := 0.0
func _process_following(delta: float) -> void:
	if not target:
		return
	
	if follow_progress > 0:
		follow_progress -= delta
		var speed := (1.0 - follow_progress) * 60.0
		global_position = LerpHelper.lv2(global_position, target.global_position, speed, delta)
	else:
		global_position = target.global_position

func set_target(new_target: Node = null, time := 1.0) -> void:
	if new_target and new_target is not Node2D and target is not Control:
		push_error("WorldCamera's target is set to " + target.name + ", which is not a Node2D or Control!")
		return
	
	target = new_target
	follow_progress = time

func reset() -> void:
	target = null
	global_position = Vector2(768, 432) / 2.0
	shake = 0.0
#endregion targetting/follow


#region Looking 👀
var looking := Vector2.ZERO
const LOOK_MAX := Vector2(18, 48)
func _process_looking(delta: float) -> void:
	var player: CharacterBody2D = GameCS.Player
	if not player: return
	
	if not player.IsMoving():
		looking.x = LerpHelper.lf(looking.x, 0.0, 2.0, delta)
		if Input.is_action_pressed("up"):
			looking.y = LerpHelper.lf(looking.y, -LOOK_MAX.y, 8.0, delta)
		elif Input.is_action_pressed("down"):
			looking.y = LerpHelper.lf(looking.y,  LOOK_MAX.y, 8.0, delta)
		else:
			looking.y = LerpHelper.lf(looking.y,  0.0, 8.0, delta)
	else:
		looking.y = LerpHelper.lf(looking.y,  0.0, 8.0, delta)
		if player.velocity.x > 0:
			looking.x = LerpHelper.lf(looking.x,  LOOK_MAX.x, 2.0, delta)
		elif player.velocity.x < 0:
			looking.x = LerpHelper.lf(looking.x, -LOOK_MAX.x, 2.0, delta)
#endregion looking
