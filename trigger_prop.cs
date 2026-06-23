using Godot;
using System;

public partial class trigger_prop : Area2D{

    [Export] public string TargetNodeId = "wanderer";
    [Export] public string Description = "An injured local traveler begs for supplies.";
    
    private bool _canInteract = false;

    public override void _Ready(){

        BodyEntered += (body) => { if (body is exile_player) _canInteract = true; };
        BodyExited += (body) => { if (body is exile_player) _canInteract = false; };
    }

    public override void _Process(double delta)  {
        if (_canInteract && (Input.IsActionJustPressed("ui_accept") || Input.IsPhysicalKeyPressed(Key.Space)))
        {
            dialog_ui.Instance.OpenDialogue(TargetNodeId, Description);
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
                Color themeColor = new Color(0.10f, 0.72f, 0.45f); // Mint Green (Wanderer)
        if (TargetNodeId == "chest" || TargetNodeId == "merchant") themeColor = new Color(0.95f, 0.60f, 0.10f); // Amber (Chest/Merchant)
        if (TargetNodeId == "dummy") themeColor = new Color(0.90f, 0.25f, 0.25f); // Crimson (Dummy)

               DrawRect(new Rect2(-15, -15, 30, 30), themeColor);
    }
}