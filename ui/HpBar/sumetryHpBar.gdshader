shader_type canvas_item;

uniform float progress: hint_range(0.0, 1.0) = 1.0;
uniform float progress_tail: hint_range(0.0, 1.0) = 1.0;
uniform vec3 tail_color: source_color = vec3(1.0);

void fragment() {
	if (UV.x > 0.5)
		COLOR.a = UV.x > progress_tail/2.0 + 0.5 ? 0.0 : COLOR.a;
		COLOR.rgb = UV.x > progress/2.0 + 0.5 && UV.x < progress_tail/2.0 + 0.5 ? tail_color : COLOR.rgb;
	if (UV.x <= 0.5)
		COLOR.a = UV.x < 0.5 - progress_tail/2.0 ? 0.0 : COLOR.a;
		COLOR.rgb = UV.x < 0.5 - progress/2.0 && UV.x < progress_tail/2.0 + 0.5 ? tail_color : COLOR.rgb;
	
		
	
	
	//COLOR.a = UV.x > progress_tail ? 0.0 : COLOR.a;
	//COLOR.rgb = UV.x > progress && UV.x < progress_tail ? tail_color : COLOR.rgb;
}