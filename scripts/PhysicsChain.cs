using Godot;
using System.Collections.Generic;

public partial class PhysicsChain : Node2D
{
    [Export] public int ChainSegments = 6;
    [Export] public float SegmentDistance = 30f;
    [Export] public PackedScene? SegmentScene;

    private readonly List<RigidBody2D> _segments = new();
    private readonly List<Joint2D> _joints = new();
    private Line2D? _rope;

    public override void _Ready()
    {
        CreateChain();
        _rope = new Line2D
        {
            Width = 6f,
            DefaultColor = new Color(0.9f, 0.8f, 0.6f),
            BeginCapMode = Line2D.LineCapMode.Round,
            EndCapMode = Line2D.LineCapMode.Round
        };
        AddChild(_rope);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_rope == null || _segments.Count == 0) return;
        _rope.ClearPoints();
        for (int i = 0; i < _segments.Count; i++)
        {
            _rope.AddPoint(ToLocal(_segments[i].GlobalPosition));
        }
    }

    private void CreateChain()
    {
        if (SegmentScene == null) return;

        RigidBody2D? prev = null;
        for (int i = 0; i < ChainSegments; i++)
        {
            var seg = SegmentScene.Instantiate<RigidBody2D>();
            seg.Position = new Vector2(i * SegmentDistance, 0);
            AddChild(seg);
            _segments.Add(seg);

            if (i > 0 && prev != null)
            {
                var j = new PinJoint2D
                {
                    NodeA = prev.GetPath(),
                    NodeB = seg.GetPath(),
                    Position = prev.Position + new Vector2(SegmentDistance * 0.5f, 0)
                };
                AddChild(j);
                _joints.Add(j);
            }
            prev = seg;
        }

        if (_segments.Count > 0)
        {
            var anchor = new PinJoint2D
            {
                NodeA = GetPath(),
                NodeB = _segments[0].GetPath(),
                Position = _segments[0].Position
            };
            AddChild(anchor);
        }
    }

    public void ApplyForceToSegment(int i, Vector2 impulse)
    {
        if (i >= 0 && i < _segments.Count)
            _segments[i].ApplyCentralImpulse(impulse);
    }
}
