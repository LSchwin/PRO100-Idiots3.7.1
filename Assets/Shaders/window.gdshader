shader_type canvas_item;

uniform sampler2D background_texture: source_color, filter_nearest;
uniform vec2 parallax = vec2(1.0);

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	vec4 background = texture(background_texture, SCREEN_UV);
	COLOR.rgb = background.rgb;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
