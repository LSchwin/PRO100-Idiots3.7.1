shader_type canvas_item;

instance uniform float alpha_mult = 1.0;
varying vec4 modulate;

void vertex() {
	modulate = COLOR;
}

void fragment() {
	COLOR = texture(TEXTURE, UV) * modulate;
	
	float time = (sin(TIME * 0.5)) * 2.0 + 1.0;
	const float EPSILON = 0.01;
	float uv = SCREEN_UV.x + SCREEN_UV.y * (9.0/16.0); 
	if (uv >= time - EPSILON && uv <= time + EPSILON) {
		float color = uv * time;
		COLOR.rgb += vec3(color) * alpha_mult;
	}
}
