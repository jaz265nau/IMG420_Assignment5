using Godot;

public partial class ParticleController : GpuParticles2D
{
	private ShaderMaterial? _shaderMaterial;
	private float _time;

	public override void _Ready()
	{
		var proc = new ParticleProcessMaterial
		{
			Direction = new Vector3(0, -1, 0),
			Spread = 45f,
			InitialVelocityMin = 90f,
			InitialVelocityMax = 140f,
			Gravity = Vector3.Zero,
			ScaleMin = 0.8f,
			ScaleMax = 1.3f,
			EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
			EmissionBoxExtents = new Vector3(22, 8, 0)
		};
		ProcessMaterial = proc;

		_shaderMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/custom_particle.gdshader") };
		Material = _shaderMaterial;
		Texture = MakeCircleTexture(16);

		Amount = 220;
		Lifetime = 1.8f;
		SpeedScale = 1f;
		Emitting = true;
	}

	public override void _Process(double delta)
	{
		_time += (float)delta;
		_shaderMaterial?.SetShaderParameter("time_scale", _time);
		_shaderMaterial?.SetShaderParameter("wave_intensity", 0.08f);
	}

	private static Texture2D MakeCircleTexture(int size)
	{
		var img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
		float r = size * 0.5f;
		Vector2 c = new Vector2(r, r);
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				var p = new Vector2(x, y);
				float d = p.DistanceTo(c);
				float a = Mathf.SmoothStep(1.0f, 0.0f, Mathf.Clamp((d - (r * 0.8f)) / (r * 0.2f), 0, 1));
				img.SetPixel(x, y, new Color(1, 1, 1, a));
			}
		}
		return ImageTexture.CreateFromImage(img);
	}
}
