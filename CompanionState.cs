using Godot;
using System;

public partial class CompanionState : Node
{
public static CompanionState Instance { get; private set; }

// inital values i have set anyone can change while paying game.


public int Friendship { get; private set; } = 90;
public int Chaos { get; private set; } = 30;
public int Rivalry { get; private set; } = 75;

public event Action<string> OnStateChanged;
public event Action<int, int, int> OnScoresUpdated;

private string _activeTrait = "Friendly";

public override void _Ready(){

    Instance = this;
}

public void UpdateState(int f_change, int c_change, int r_change)
{
    Friendship = Math.Clamp(Friendship + f_change, 0, 100);
    Chaos = Math.Clamp(Chaos + c_change, 0, 100);
    Rivalry = Math.Clamp(Rivalry + r_change, 0, 100);

    OnScoresUpdated?.Invoke(Friendship, Chaos, Rivalry);

    string nextTrait = GetDominantTrait();
    if (nextTrait != _activeTrait)
    {
        _activeTrait = nextTrait;
        OnStateChanged?.Invoke(nextTrait);
    }
}

public string GetDominantTrait()
{
    if (Friendship >= Chaos && Friendship >= Rivalry) return "Friendly";
    if (Chaos >= Friendship && Chaos >= Rivalry) return "Chaotic";
    return "Adversarial";
}


}