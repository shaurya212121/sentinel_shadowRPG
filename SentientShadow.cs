using Godot;
using System;

public partial class SentientShadow : Node2D
{
    [Export] public NodePath PlayerPath;
    [Export] public float FollowDelay = 0.08f;
    [Export] public Vector2 FollowOffset = new Vector2(0, -35);

    private exile_player _player;
    private Color _currentColor = new Color(0.06f, 0.72f, 0.50f, 0.80f); // Default Mint Green colour 

    public override void _Ready()
    {
        if (PlayerPath != null) _player = GetNode<exile_player>(PlayerPath);

        if (CompanionState.Instance != null){

            CompanionState.Instance.OnStateChanged += OnCompanionStateChanged;
            OnCompanionStateChanged(CompanionState.Instance.GetDominantTrait());
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player != null)
        {
            Vector2 targetPosition = _player.GlobalPosition + FollowOffset;
            GlobalPosition = GlobalPosition.Lerp(targetPosition, FollowDelay);
        }
        QueueRedraw();
    }

    private void OnCompanionStateChanged(string nextState)
    {
        switch (nextState)
        {
            case "Friendly":
                _currentColor = new Color(0.06f, 0.72f, 0.50f, 0.80f); // Green Rectangle
                break;
            case "Chaotic":
                _currentColor = new Color(0.95f, 0.60f, 0.10f, 0.80f); // Amber Orange Rectangle
                break;
            case "Adversarial":
                _currentColor = new Color(0.90f, 0.25f, 0.25f, 0.80f); // Crimson Red Rectangle
                break;
        }
    }

    public override void _Draw() {
       
        DrawRect(new Rect2(-8, -8, 16, 16), _currentColor);
    }

    protected override void Dispose(bool disposing)
    {
        if (CompanionState.Instance != null)
        {
            CompanionState.Instance.OnStateChanged -= OnCompanionStateChanged;
        }
        base.Dispose(disposing);
    }
}