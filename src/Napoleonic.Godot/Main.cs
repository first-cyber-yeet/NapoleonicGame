using Godot;

namespace Napoleonic.GodotApp;

public partial class Main : Control
{
    private Label _status = null!;

    public override void _Ready()
    {
        BuildMenu();
    }

    private void BuildMenu()
    {
        var background = new ColorRect
        {
            Color = new Color("#151b23"),
            MouseFilter = MouseFilterEnum.Ignore
        };
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(background);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);

        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(660, 480)
        };
        center.AddChild(panel);

        var layout = new VBoxContainer();
        layout.AddThemeConstantOverride("separation", 18);
        panel.AddChild(layout);

        var eyebrow = new Label
        {
            Text = "EUROPE • 1800",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        eyebrow.AddThemeColorOverride("font_color", new Color("#c5a46d"));
        eyebrow.AddThemeFontSizeOverride("font_size", 15);
        layout.AddChild(eyebrow);

        var title = new Label
        {
            Text = "NAPOLEONIC\nCONQUEST",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeColorOverride("font_color", new Color("#f0e5cf"));
        title.AddThemeFontSizeOverride("font_size", 42);
        layout.AddChild(title);

        var subtitle = new Label
        {
            Text = "A strategy game of empires, armies, and ambition.",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        subtitle.AddThemeColorOverride("font_color", new Color("#aeb6c1"));
        layout.AddChild(subtitle);

        var spacer = new Control { CustomMinimumSize = new Vector2(0, 12) };
        layout.AddChild(spacer);

        var startButton = CreateMenuButton("NEW CAMPAIGN");
        startButton.Pressed += OnNewCampaignPressed;
        layout.AddChild(startButton);

        var continueButton = CreateMenuButton("CONTINUE");
        continueButton.Disabled = true;
        layout.AddChild(continueButton);

        var optionsButton = CreateMenuButton("OPTIONS");
        optionsButton.Pressed += () => SetStatus("Options will be added in a later milestone.");
        layout.AddChild(optionsButton);

        var quitButton = CreateMenuButton("QUIT");
        quitButton.Pressed += () => GetTree().Quit();
        layout.AddChild(quitButton);

        _status = new Label
        {
            Text = "FOUNDATION BUILD • CAMPAIGN SYSTEM IN DEVELOPMENT",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        _status.AddThemeColorOverride("font_color", new Color("#c5a46d"));
        _status.AddThemeFontSizeOverride("font_size", 12);
        layout.AddChild(_status);
    }

    private static Button CreateMenuButton(string text)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(340, 46),
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter
        };
        button.AddThemeFontSizeOverride("font_size", 16);
        return button;
    }

    private void OnNewCampaignPressed()
    {
        SetStatus("Campaign setup is the next implementation milestone.");
    }

    private void SetStatus(string message)
    {
        _status.Text = message;
    }
}
