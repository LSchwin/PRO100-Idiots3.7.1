shader_type canvas_item;

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_nearest, source_color;
//global uniform sampler2D dissolve_texture : filter_nearest, source_color;
instance uniform float flash = 0.0;
//instance uniform float dissolve: hint_range(0.0, 1.0) = 0.0;
varying vec4 modulate;

void vertex() {
	modulate = COLOR;
}

void fragment() {
	vec4 color = texture(SCREEN_TEXTURE, SCREEN_UV);
	
	// Flash
	color.rgb += vec3(flash);
	color *= modulate;
	
	//// Dissolve
	//float d = texture(dissolve_texture, SCREEN_UV).r * 0.99;
	//color -= floor(dissolve + d);
	
	// Finish
	COLOR = color;
}
