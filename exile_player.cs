using Godot;
using System;

public partial class exile_player : CharacterBody2D{
    [Export] public float Speed = 180.0f;
    
    private Vector2 _targetPosition;
    private bool _isMovingToTarget = false;

    public override void _Ready(){
        _targetPosition = GlobalPosition;
    }

    public override void _Input(InputEvent @event)
    {
// vv imp here this line below allows rectangles to move along with yuor mouse click 

               if (@event is InputEventMouseButton mouseButton && mouseButton.Pressed && mouseButton.ButtonIndex == MouseButton.Left)
        {
            _targetPosition = GetGlobalMousePosition();
            _isMovingToTarget = true;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

        if (inputDir != Vector2.Zero)
        {
                   _isMovingToTarget = false;
            Velocity = inputDir.Normalized() * Speed;
        }

        else if (_isMovingToTarget)
        {
                        Vector2 toTarget = _targetPosition - GlobalPosition;

            if (toTarget.Length() > 5.0f){
                Velocity = toTarget.Normalized() * Speed;
            }
            else{
                Velocity = Vector2.Zero;
                _isMovingToTarget = false;
            }
        }
        else{
            Velocity = Vector2.Zero;
        }

        MoveAndSlide(); 
        QueueRedraw();
    }

    public override void _Draw(){
                DrawRect(new Rect2(-10, -10, 20, 20), new Color(0.15f, 0.45f, 0.90f));
    }
}