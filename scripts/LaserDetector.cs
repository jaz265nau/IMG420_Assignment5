using Godot;

public partial class LaserDetector : Node2D
{
    [Export] public float LaserLength = 520f;
    [Export] public Color LaserColorCore = new Color(1, 1, 1, 1);
    [Export] public Color LaserColorOuter = new Color(1, 0.25f, 0.25f, 1);
    [Export] public NodePath PlayerPath = new NodePath("../Player");

    private RayCast2D _ray = null!;
    private Line2D _beam = null!;
    private Node2D? _player;
    private bool _latched;
    private Timer _cooldown = null!;
    private Sprite2D _hit = null!;

    public override void _Ready()
    {
        _player = GetNodeOrNull<Node2D>(PlayerPath);

        _ray = new RayCast2D
        {
            TargetPosition = new Vector2(LaserLength, 0),
            Enabled = true,
            CollideWithBodies = true,
            CollideWithAreas = false,
            CollisionMask = 1 << 0
        };
        AddChild(_ray);

        _beam = new Line2D
        {
            Width = 5f,
            BeginCapMode = Line2D.LineCapMode.Round,
            EndCapMode = Line2D.LineCapMode.Round
        };
        var grad = new Gradient();
        grad.Colors = new Color[] { LaserColorOuter, LaserColorCore, LaserColorOuter };
        grad.Offsets = new float[] { 0f, 0.5f, 1f };
        _beam.Gradient = grad;

        _beam.AddPoint(Vector2.Zero);
        _beam.AddPoint(new Vector2(LaserLength, 0));
        AddChild(_beam);

        _hit = new Sprite2D
        {
            Texture = MakeCircleTexture(18),
            Modulate = new Color(1, 0.3f, 0.3f, 0.9f),
            Visible = false
        };
        AddChild(_hit);

        _cooldown = new Timer { OneShot = true, WaitTime = 0.9 };
        _cooldown.Timeout += () => { _latched = false; };
        AddChild(_cooldown);
    }

    public override void _PhysicsProcess(double delta)
    {
        _ray.ForceRaycastUpdate();
        bool coll = _ray.IsColliding();
        Vector2 end = coll ? _ray.GetCollisionPoint() - GlobalPosition : new Vector2(LaserLength, 0);
        _beam.SetPointPosition(0, Vector2.Zero);
        _beam.SetPointPosition(1, end);
        _hit.Visible = coll;
        if (coll) _hit.GlobalPosition = _ray.GetCollisionPoint();
        if (!_latched && coll && _ray.GetCollider() == _player)
        {
            _latched = true;
            GD.Print("ALARM! Player detected!");
            if (!_cooldown.IsStopped()) _cooldown.Stop();
            _cooldown.Start();
        }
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
                float a = Mathf.SmoothStep(1.0f, 0.0f, Mathf.Clamp((d - (r * 0.6f)) / (r * 0.4f), 0, 1));
                img.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        return ImageTexture.CreateFromImage(img);
    }
}
