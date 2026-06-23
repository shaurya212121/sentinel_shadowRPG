using Godot;
using System;
using System.Collections.Generic;

public partial class dialog_ui : CanvasLayer
{
    public static dialog_ui Instance { get; private set; }

    private Panel _uiFrame;
    private RichTextLabel _dialogueLabel;
    private HBoxContainer _btnContainer;
    private string _currentTrigger = "";

    private ProgressBar _friendshipBar;
    private ProgressBar _chaosBar;
    private ProgressBar _rivalryBar;
    private Label _friendshipValueLabel;
    private Label _chaosValueLabel;
    private Label _rivalryValueLabel;
    private Label _dominantStateLabel;
    private Label _dialogueSourceLabel;

    private RichTextLabel _consoleTextLabel;
    private List<string> _consoleLogs = new();

    public override void _Ready()
    {
        Instance = this;

        _uiFrame = GetNode<Panel>("Panel");
        _dialogueLabel = GetNode<RichTextLabel>("Panel/RichTextLabel");
        _btnContainer = GetNode<HBoxContainer>("Panel/HBoxContainer");
        
        _uiFrame.Size = new Vector2(600, 130);
        _uiFrame.Position = new Vector2(250, 270);
        _uiFrame.Hide();

        BuildStaticWorkspaceUI();
        BuildInspectorUI();
        BuildConsoleUI();

        UpdateSidebarUI();
        LogConsole("UI_Engine", "G-Core workspace generated programmatically. 8-File system synced.", "success");
    }

    public void DisplayDialogue(string nodeId)
    {
        _currentTrigger = nodeId;
        _uiFrame.Show();
        _dialogueLabel.Text = "Interacting with object... Choice expected.";

        foreach (Node child in _btnContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (nodeId == "wanderer")
        {
            CreateOptionButton("Help Wanderer (+20 Friendship)", 1);
            CreateOptionButton("Steal Belongings (+25 Chaos)", 2);
        }
        else if (nodeId == "chest" || nodeId == "merchant")
        {
            CreateOptionButton("Leave Share (+15 Friendship)", 1);
            CreateOptionButton("Take Loot (+30 Chaos)", 2);
        }
        else if (nodeId == "dummy")
        {
            CreateOptionButton("Spar Practice (+15 Friendship)", 1);
            CreateOptionButton("Mock Duel (+25 Rivalry)", 2);
        }
    }

    public void OpenDialogue(string nodeId, string desc)
    {
        LogConsole("Interaction", $"Triggered dialogue for {nodeId}.", "warn");
        DisplayDialogue(nodeId);
    }

    private void CreateOptionButton(string caption, int choiceId)
    {
        Button btn = new Button { Text = caption };
        btn.Pressed += () => ResolveChoice(choiceId);
        _btnContainer.AddChild(btn);
    }

    private void ResolveChoice(int choiceId)
    {
        if (CompanionState.Instance == null) return;

        int oldF = CompanionState.Instance.Friendship;
        int oldC = CompanionState.Instance.Chaos;
        int oldR = CompanionState.Instance.Rivalry;

        if (_currentTrigger == "wanderer")
        {
            if (choiceId == 1) CompanionState.Instance.UpdateState(20, -10, -5);
            else if (choiceId == 2) CompanionState.Instance.UpdateState(-10, 25, 5);
        }
        else if (_currentTrigger == "chest" || _currentTrigger == "merchant")
        {
            if (choiceId == 1) CompanionState.Instance.UpdateState(15, -5, -5);
            else if (choiceId == 2) CompanionState.Instance.UpdateState(-15, 30, 10);
        }
        else if (_currentTrigger == "dummy")
        {
            if (choiceId == 1) CompanionState.Instance.UpdateState(15, -5, 10);
            else if (choiceId == 2) CompanionState.Instance.UpdateState(-5, 5, 25);
        }

        int newF = CompanionState.Instance.Friendship;
        int newC = CompanionState.Instance.Chaos;
        int newR = CompanionState.Instance.Rivalry;

        LogConsole("CompanionState", $"Applied modifiers: F{(newF - oldF):+0;-0;+0}, C{(newC - oldC):+0;-0;+0}, R{(newR - oldR):+0;-0;+0}", "info");
        
        UpdateSidebarUI();
        _uiFrame.Hide();
    }

    private Label AddLabel(Node parent, string text, Vector2 pos, int fontSize = 11, Color? color = null)
    {
        Label lbl = new Label { Text = text, Position = pos };
        lbl.AddThemeFontSizeOverride("font_size", fontSize);
        if (color.HasValue) lbl.AddThemeColorOverride("font_color", color.Value);
        parent.AddChild(lbl);
        return lbl;
    }

    private ProgressBar AddBar(Node parent, Vector2 pos)
    {
        ProgressBar bar = new ProgressBar { Size = new Vector2(220, 10), Position = pos, ShowPercentage = false };
        parent.AddChild(bar);
        return bar;
    }

    private void BuildStaticWorkspaceUI()
    {
        Panel topBar = new Panel { Size = new Vector2(1152, 40), Position = Vector2.Zero };
        AddChild(topBar);

        AddLabel(topBar, " sentinel_shadowRPG (DEBUG) - C# Engine Active", new Vector2(15, 8), 12);

        Panel leftPanel = new Panel { Size = new Vector2(210, 608), Position = new Vector2(0, 40) };
        AddChild(leftPanel);

        string hierarchyText = "Scene Tree:\n\n Screen1 (Node2D)\n   TileMap (WorldLayout)\n   Player (exile_player)\n   CompanionState (Autoload)\n   dialogue_ui (CanvasLayer)";
        AddLabel(leftPanel, hierarchyText, new Vector2(15, 15), 10);
    }

    private void BuildInspectorUI()
    {
        Panel rightPanel = new Panel { Size = new Vector2(252, 608), Position = new Vector2(900, 40) };
        AddChild(rightPanel);

        AddLabel(rightPanel, " CompanionState.cs", new Vector2(15, 15), 12, new Color(0.3f, 0.6f, 1.0f));

        // Friendship Section
        AddLabel(rightPanel, "Friendship", new Vector2(15, 90));
        _friendshipValueLabel = AddLabel(rightPanel, "0 / 100", new Vector2(180, 90));
        _friendshipBar = AddBar(rightPanel, new Vector2(15, 115));

        // Chaos Section
        AddLabel(rightPanel, "Chaos", new Vector2(15, 140));
        _chaosValueLabel = AddLabel(rightPanel, "0 / 100", new Vector2(180, 140));
        _chaosBar = AddBar(rightPanel, new Vector2(15, 165));

        // Rivalry Section
        AddLabel(rightPanel, "Rivalry", new Vector2(15, 190));
        _rivalryValueLabel = AddLabel(rightPanel, "0 / 100", new Vector2(180, 190));
        _rivalryBar = AddBar(rightPanel, new Vector2(15, 215));

        // Active State Evaluators
        AddLabel(rightPanel, "DOMINANT STATE", new Vector2(15, 290), 9, new Color(0.5f, 0.5f, 0.5f));
        _dominantStateLabel = AddLabel(rightPanel, "FRIENDLY", new Vector2(15, 310), 16, new Color(0.10f, 0.72f, 0.45f));

        AddLabel(rightPanel, "CURRENT DIALOGUE SOURCE", new Vector2(15, 350), 9, new Color(0.5f, 0.5f, 0.5f));
        _dialogueSourceLabel = AddLabel(rightPanel, "res://dialogue/dialogue_friendly.txt", new Vector2(15, 370), 10, new Color(0.95f, 0.60f, 0.10f));
    }

    private void BuildConsoleUI()
    {
        Panel consoleFrame = new Panel { Size = new Vector2(670, 188), Position = new Vector2(220, 450) };
        AddChild(consoleFrame);

        AddLabel(consoleFrame, "C# Engine Output Console", new Vector2(15, 10), 11, new Color(0.4f, 0.6f, 0.9f));

        _consoleTextLabel = new RichTextLabel 
        { 
            Size = new Vector2(640, 140), 
            Position = new Vector2(15, 35), 
            BbcodeEnabled = true 
        };
        _consoleTextLabel.AddThemeFontSizeOverride("font_size", 10);
        consoleFrame.AddChild(_consoleTextLabel);
    }

    private void LogConsole(string module, string message, string type = "info")
    {
        string colorCode = "white";
        if (type == "success") colorCode = "green";
        if (type == "warn") colorCode = "yellow";
        if (type == "info") colorCode = "cyan";

        string formattedMsg = $"[color=gray][{DateTime.Now.ToString("HH:mm:ss")}][/color] [color=indigo][{module}][/color] [color={colorCode}]{message}[/color]";
        _consoleLogs.Add(formattedMsg);

        if (_consoleLogs.Count > 10) _consoleLogs.RemoveAt(0);

        _consoleTextLabel.Clear();
        foreach (var log in _consoleLogs)
        {
            _consoleTextLabel.AppendText(log + "\n");
        }
    }

    private void UpdateSidebarUI()
    {
        if (CompanionState.Instance == null) return;

        int f = CompanionState.Instance.Friendship;
        int c = CompanionState.Instance.Chaos;
        int r = CompanionState.Instance.Rivalry;
        string trait = CompanionState.Instance.GetDominantTrait();

        _friendshipBar.Value = f;
        _chaosBar.Value = c;
        _rivalryBar.Value = r;

        _friendshipValueLabel.Text = $"{f} / 100";
        _chaosValueLabel.Text = $"{c} / 100";
        _rivalryValueLabel.Text = $"{r} / 100";

        _dominantStateLabel.Text = trait.ToUpper();
        _dialogueSourceLabel.Text = $"res://dialogue/dialogue_{trait.ToLower()}.txt";

        Color textColor = new Color(0.10f, 0.72f, 0.45f); // Green
        if (trait == "Chaotic") textColor = new Color(0.95f, 0.60f, 0.10f); // Orange
        if (trait == "Adversarial") textColor = new Color(0.90f, 0.25f, 0.25f); // Red
        _dominantStateLabel.AddThemeColorOverride("font_color", textColor);
    }
}