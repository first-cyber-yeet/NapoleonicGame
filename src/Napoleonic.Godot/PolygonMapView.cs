using System.Text.Json;
using Godot;

namespace Napoleonic.GodotApp;

public sealed class PolygonRegionInfo
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Country { get; init; } = "";
    public string CountryCode { get; init; } = "";
    public string SourceType { get; init; } = "";
    public List<Vector2[]> Parts { get; } = [];
}

public partial class PolygonMapView : Control
{
    private readonly List<PolygonRegionInfo> _regions = [];
    private readonly Dictionary<string, Color> _countryColors = new(StringComparer.Ordinal);
    private PolygonRegionInfo? _hovered;
    private PolygonRegionInfo? _selected;
    private Vector2 _projectedMin = new(float.PositiveInfinity, float.PositiveInfinity);
    private Vector2 _projectedMax = new(float.NegativeInfinity, float.NegativeInfinity);
    private Vector2 _pan = Vector2.Zero;
    private float _zoom = 1f;
    private bool _dragging;
    private Vector2 _lastMouse;
    private string _loadError = "";

    public event Action<PolygonRegionInfo?>? RegionHovered;
    public event Action<PolygonRegionInfo?>? RegionSelected;

    private const double CenterLon = 20.0 * Math.PI / 180.0;
    private const double CenterLat = 40.0 * Math.PI / 180.0;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        FocusMode = FocusModeEnum.All;
        LoadMap("res://Data/Maps/godot-regions.geojson");
    }

    private void LoadMap(string path)
    {
        if (!Godot.FileAccess.FileExists(path))
        {
            _loadError = "Map data missing. Extract godot-regions.geojson from the Natural Earth polygon-map artifact into Data/Maps/.";
            QueueRedraw();
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(Godot.FileAccess.GetFileAsString(path));
            foreach (var feature in document.RootElement.GetProperty("features").EnumerateArray())
            {
                var properties = feature.GetProperty("properties");
                var region = new PolygonRegionInfo
                {
                    Id = feature.GetProperty("id").GetString() ?? "",
                    Name = ReadString(properties, "name_en", "name"),
                    Country = ReadString(properties, "admin"),
                    CountryCode = ReadString(properties, "adm0_a3"),
                    SourceType = ReadString(properties, "type_en", "type")
                };
                var geometry = feature.GetProperty("geometry");
                var type = geometry.GetProperty("type").GetString();
                var coordinates = geometry.GetProperty("coordinates");
                if (type == "Polygon")
                    AddPolygon(region, coordinates);
                else if (type == "MultiPolygon")
                    foreach (var polygon in coordinates.EnumerateArray())
                        AddPolygon(region, polygon);
                if (region.Parts.Count > 0)
                    _regions.Add(region);
            }

            foreach (var region in _regions)
            {
                if (!_countryColors.ContainsKey(region.CountryCode))
                    _countryColors[region.CountryCode] = Palette[(region.CountryCode.Aggregate(17, (hash, character) => unchecked(hash * 31 + character)) & int.MaxValue) % Palette.Length];
            }
            _loadError = "";
            QueueRedraw();
        }
        catch (Exception exception)
        {
            _loadError = $"Could not read polygon map: {exception.Message}";
            GD.PushError(_loadError);
            QueueRedraw();
        }
    }

    private static readonly Color[] Palette =
    [
        new("#9b765b"), new("#657f91"), new("#8c956b"), new("#8d6f83"),
        new("#a18c58"), new("#6f8e83"), new("#9b6e62"), new("#777d9a"),
        new("#9a8b7b"), new("#66818d"), new("#8c7c5e"), new("#7c8b70")
    ];

    private static string ReadString(JsonElement element, params string[] names)
    {
        foreach (var name in names)
            if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                return value.GetString() ?? "";
        return "";
    }

    private void AddPolygon(PolygonRegionInfo region, JsonElement polygonCoordinates)
    {
        var exterior = polygonCoordinates[0];
        var points = new List<Vector2>();
        foreach (var coordinate in exterior.EnumerateArray())
        {
            var lon = coordinate[0].GetDouble() * Math.PI / 180.0;
            var lat = coordinate[1].GetDouble() * Math.PI / 180.0;
            var projected = Project(lon, lat);
            points.Add(projected);
            _projectedMin = new Vector2(Mathf.Min(_projectedMin.X, projected.X), Mathf.Min(_projectedMin.Y, projected.Y));
            _projectedMax = new Vector2(Mathf.Max(_projectedMax.X, projected.X), Mathf.Max(_projectedMax.Y, projected.Y));
        }
        if (points.Count >= 3)
            region.Parts.Add(points.ToArray());
    }

    private static Vector2 Project(double lon, double lat)
    {
        var delta = lon - CenterLon;
        var sinLat = Math.Sin(lat);
        var cosLat = Math.Cos(lat);
        var sin0 = Math.Sin(CenterLat);
        var cos0 = Math.Cos(CenterLat);
        var denominator = 1.0 + sin0 * sinLat + cos0 * cosLat * Math.Cos(delta);
        var k = Math.Sqrt(2.0 / Math.Max(denominator, 0.000001));
        var x = k * cosLat * Math.Sin(delta);
        var y = k * (cos0 * sinLat - sin0 * cosLat * Math.Cos(delta));
        return new Vector2((float)x, (float)-y);
    }

    private float MapScale
    {
        get
        {
            var bounds = _projectedMax - _projectedMin;
            if (bounds.X <= 0 || bounds.Y <= 0 || Size.X <= 0 || Size.Y <= 0)
                return 1f;
            return Mathf.Min(Size.X / bounds.X, Size.Y / bounds.Y) * 0.94f * _zoom;
        }
    }

    private Vector2 ToScreen(Vector2 point)
    {
        var center = (_projectedMin + _projectedMax) * 0.5f;
        return Size * 0.5f + _pan + (point - center) * MapScale;
    }

    private Vector2 ToMap(Vector2 screen)
    {
        var center = (_projectedMin + _projectedMax) * 0.5f;
        return center + (screen - Size * 0.5f - _pan) / MapScale;
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), new Color("#17212a"));
        if (!string.IsNullOrEmpty(_loadError))
        {
            DrawString(ThemeDB.FallbackFont, new Vector2(24, 42), _loadError, HorizontalAlignment.Left, -1, 16, new Color("#e5c28a"));
            return;
        }

        foreach (var region in _regions)
        {
            var baseColor = _countryColors.GetValueOrDefault(region.CountryCode, new Color("#7d8490"));
            var fill = region == _selected ? new Color("#d0ae70") :
                region == _hovered ? baseColor.Lightened(0.35f) : baseColor;
            foreach (var part in region.Parts)
            {
                var screen = part.Select(ToScreen).ToArray();
                DrawColoredPolygon(screen, fill);
                DrawPolyline(Closed(screen), new Color("#202a32"), 0.65f, true);
            }
        }

        DrawString(ThemeDB.FallbackFont, new Vector2(14, Size.Y - 16),
            $"NATURAL EARTH ADMIN-1 • {_regions.Count:N0} SOURCE REGIONS • NOT 1800 OWNERSHIP",
            HorizontalAlignment.Left, -1, 12, new Color("#d7c6a6"));
    }

    private static Vector2[] Closed(Vector2[] points)
    {
        var result = new Vector2[points.Length + 1];
        Array.Copy(points, result, points.Length);
        result[^1] = points[0];
        return result;
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton button)
        {
            if (button.ButtonIndex == MouseButton.WheelUp && button.Pressed)
                _zoom = Mathf.Min(8f, _zoom * 1.15f);
            else if (button.ButtonIndex == MouseButton.WheelDown && button.Pressed)
                _zoom = Mathf.Max(0.7f, _zoom / 1.15f);
            else if (button.ButtonIndex == MouseButton.Middle)
            {
                _dragging = button.Pressed;
                _lastMouse = button.Position;
            }
            else if (button.ButtonIndex == MouseButton.Left && button.Pressed)
            {
                _selected = FindRegion(button.Position);
                RegionSelected?.Invoke(_selected);
            }
            QueueRedraw();
            AcceptEvent();
        }
        else if (@event is InputEventMouseMotion motion)
        {
            if (_dragging && (motion.ButtonMask & MouseButtonMask.Middle) != 0)
                _pan += motion.Position - _lastMouse;
            _lastMouse = motion.Position;
            var next = FindRegion(motion.Position);
            if (next != _hovered)
            {
                _hovered = next;
                RegionHovered?.Invoke(_hovered);
            }
            QueueRedraw();
        }
    }

    private PolygonRegionInfo? FindRegion(Vector2 screenPoint)
    {
        if (_regions.Count == 0 || MapScale <= 0)
            return null;
        var mapPoint = ToMap(screenPoint);
        for (var i = _regions.Count - 1; i >= 0; i--)
            foreach (var part in _regions[i].Parts)
                if (Geometry2D.IsPointInPolygon(mapPoint, part))
                    return _regions[i];
        return null;
    }
}
