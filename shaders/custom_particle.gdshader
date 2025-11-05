shader_type canvas_item;
uniform float wave_intensity = 0.08;
uniform float time_scale = 1.0;
uniform vec4 color_start : source_color = vec4(0.3, 0.8, 1.0, 1.0);
uniform vec4 color_end   : source_color = vec4(0.6, 0.2, 1.0, 1.0);
void fragment() {
    vec2 uv = UV;
    uv.x += sin(uv.y * 10.0 + TIME * time_scale) * wave_intensity;
    vec4 grad = mix(color_start, color_end, clamp(uv.y, 0.0, 1.0));
    vec4 texc = texture(TEXTURE, uv);
    COLOR = vec4(grad.rgb, grad.a) * texc;
}
