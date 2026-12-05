shader_type canvas_item;

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture;
instance uniform float flash = 0.0;
varying vec4 modulate;

void vertex() {
	modulate = COLOR;
}

void fragment() {
	vec4 color = texture(SCREEN_TEXTURE, SCREEN_UV);
	color.rgb += vec3(flash);
	COLOR = color * modulate;
}
