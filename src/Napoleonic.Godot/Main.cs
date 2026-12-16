using Godot;

namespace Napoleonic.GodotApp;

public partial class Main : Control
{
    private Label _status = null!;
    private Label _regionTitle = null!;
    private Label _regionDetails = null!;
    private PolygonMapView? _mapView;

    public override void _Ready() => BuildMenu();

    private void ClearUi()
    {
        foreach (var child in GetChildren())
            child.QueueFree();
    }

    private void BuildMenu()
    {
        ClearUi();
        var background = new ColorRect { Color = new Color("#151b23"), MouseFilter = MouseFilterEnum.Ignore };
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(background);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);

        var panel = new PanelContainer { CustomMinimumSize = new Vector2(660, 480) };
        center.AddChild(panel);
        var layout = new VBoxContainer();
        layout.AddThemeConstantOverride("separation", 18);
        panel.AddChild(layout);

        var eyebrow = new Label { Text = "EUROPE • 1800", HorizontalAlignment = HorizontalAlignment.Center };
        eyebrow.AddThemeColorOverride("font_color", new Color("#c5a46d"));
        eyebrow.AddThemeFontSizeOverride("font_size", 15);
        layout.AddChild(eyebrow);

        var title = new Label { Text = "NAPOLEONIC\nCONQUEST", HorizontalAlignment = HorizontalAlignment.Center };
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

        layout.AddChild(new Control { CustomMinimumSize = new Vector2(0, 12) });
        var startButton = CreateMenuButton("OPEN POLYGON MAP");
        startButton.Pressed += BuildPolygonMap;
        layout.AddChild(startButton);

        var browserButton = CreateMenuButton("BROWSER TEST GAME");
        browserButton.Pressed += () => OS.ShellOpen("https://github.com/first-cyber-yeet/NapoleonicGame/actions/workflows/build-alpha.yml");
        layout.AddChild(browserButton);

        var battleButton = CreateMenuButton("BATTLE AFTERMATH TEST");
        battleButton.Pressed += () => GetTree().ChangeSceneToFile("res://src/Napoleonic.Godot/Scenes/BattleScene.tscn");
        layout.AddChild(battleButton);

        var optionsButton = CreateMenuButton("OPTIONS");
        optionsButton.Pressed += () => SetStatus("Input configuration is planned for the next Godot milestone.");
        layout.AddChild(optionsButton);

        var quitButton = CreateMenuButton("QUIT");
        quitButton.Pressed += () => GetTree().Quit();
        layout.AddChild(quitButton);

        _status = new Label
        {
            Text = "GODOT POLYGON VIEWER • EARLY DEVELOPMENT",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        _status.AddThemeColorOverride("font_color", new Color("#c5a46d"));
        _status.AddThemeFontSizeOverride("font_size", 12);
        layout.AddChild(_status);
    }

    private void BuildPolygonMap()
    {
        ClearUi();
        var root = new VBoxContainer();
        root.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        root.AddThemeConstantOverride("separation", 6);
        AddChild(root);

        var header = new HBoxContainer();
        root.AddChild(header);
        var title = new Label { Text = "NAPOLEONIC CONQUEST  /  POLYGON MAP", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        title.AddThemeFontSizeOverride("font_size", 18);
        title.AddThemeColorOverride("font_color", new Color("#e8d8bc"));
        header.AddChild(title);
        var back = new Button { Text = "MAIN MENU" };
        back.Pressed += BuildMenu;
        header.AddChild(back);

        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        root.AddChild(body);

        var mapPanel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        body.AddChild(mapPanel);
        _mapView = new PolygonMapView { CustomMinimumSize = new Vector2(900, 600), SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        _mapView.RegionSelected += OnRegionSelected;
        mapPanel.AddChild(_mapView);

        var inspector = new PanelContainer { CustomMinimumSize = new Vector2(300, 0) };
        body.AddChild(inspector);
        var details = new VBoxContainer();
        details.AddThemeConstantOverride("separation", 10);
        inspector.AddChild(details);

        var heading = new Label { Text = "REGION INSPECTOR" };
        heading.AddThemeColorOverride("font_color", new Color("#c5a46d"));
        details.AddChild(heading);
        _regionTitle = new Label { Text = "Select a region", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _regionTitle.AddThemeFontSizeOverride("font_size", 20);
        details.AddChild(_regionTitle);
        _regionDetails = new Label
        {
            Text = "Left-click a polygon.\n\nMouse wheel: zoom\nMiddle mouse: pan",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        details.AddChild(_regionDetails);
        details.AddChild(new HSeparator());
        var note = new Label
        {
            Text = "This is a modern geographic source layer. It does not show political ownership in 1800 and is not yet the curated gameplay region layer.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        note.AddThemeColorOverride("font_color", new Color("#d0b98e"));
        details.AddChild(note);

        var footer = new Label
        {
            Text = "Map data: Natural Earth 1:10m Admin-1 • Lambert azimuthal equal-area • 1 January 1800 campaign extent",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        footer.AddThemeFontSizeOverride("font_size", 11);
        root.AddChild(footer);
    }

    private void OnRegionSelected(PolygonRegionInfo? region)
    {
        if (region is null)
        {
            _regionTitle.Text = "No region selected";
            _regionDetails.Text = "Click inside a polygon.";
            return;
        }
        _regionTitle.Text = region.Name;
        _regionDetails.Text =
            $"Country: {region.Country}\nCountry code: {region.CountryCode}\n\nSource ID: {region.Id}\nAdmin-1 type: {region.SourceType}\n\nThis polygon is a source region, not yet a playable strategic province.";
    }

    private static Button CreateMenuButton(string text)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(340, 46),
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter
        };
        button.AddThemeFontSizeOverride("font_size", 16);
        return button;
    }

    private void SetStatus(string message) => _status.Text = message;
}
