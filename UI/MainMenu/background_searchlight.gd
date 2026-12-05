extends Polygon2D

@export var others: Array[Polygon2D]

func _process(delta: float) -> void:
	rotation = sin(Time.get_ticks_msec() * 0.001) * 0.2 + 0.4
	
	for i in others.size():
		others[i].rotation = LerpHelper.la(others[i].rotation, self.rotation, (i+1)*0.5, delta)
