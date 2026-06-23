using Godot;
using System;

public partial class menu : Control
{
private Button _playBtn;
private Button _quitBtn;

public override void _Ready()
{
    _playBtn = GetNode<Button>("VBoxContainer/StartButton");
    _quitBtn = GetNode<Button>("VBoxContainer/ExitButton");
    _playBtn.Pressed += () => GetTree().ChangeSceneToFile("res://Screen1.tscn");
    _quitBtn.Pressed += () => GetTree().Quit();
}


}