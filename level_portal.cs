using Godot;
using System;

public partial class level_portal : Area2D{
    [Export] public string NextMapPath = "";

    public override void _Ready(){
       
        BodyEntered += (body) => {
            if (body is exile_player && !string.IsNullOrEmpty(NextMapPath)){
                GetTree().ChangeSceneToFile(NextMapPath);
            }
        };
    }
}
