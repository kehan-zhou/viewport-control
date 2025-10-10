public class ViewTransform
{
    #region Fields

    private float _zoom = 1.0f;
    private PointF _panOffset = PointF.Empty;

    private const float MinZoom = 0.1f;
    private const float MaxZoom = 20.0f;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the current zoom level of the view transform.
    /// </summary>
    public float Zoom
    {
        get => _zoom;
        set => SetZoom(value);
    }

    /// <summary>
    /// Gets or sets the current pan offset of the view transform.
    /// </summary>
    public PointF PanOffset
    {
        get => _panOffset;
        set => _panOffset = value;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets zoom to given value (clamped).
    /// </summary>
    /// <param name="value">New zoom value.</param>
    public void SetZoom(float value)
    {
        var clamped = Math.Clamp(value, MinZoom, MaxZoom);
        if (Math.Abs(_zoom - clamped) > 1e-6f)
        {
            _zoom = clamped;
        }
    }

    /// <summary>
    /// Zooms with the given factor while keeping the specified screen point stable (zoom at cursor).
    /// </summary>
    /// <param name="screenPoint">Reference point in screen coordinates.</param>
    /// <param name="factor">Zoom multiplier (e.g. 1.1f to zoom in).</param>
    public void ZoomAt(Point screenPoint, float factor)
    {
        float prevZoom = _zoom;
        SetZoom(_zoom * factor);

        if (Math.Abs(prevZoom - _zoom) < float.Epsilon)
            return;

        _panOffset = new PointF(
            screenPoint.X - (screenPoint.X - _panOffset.X) * (_zoom / prevZoom),
            screenPoint.Y - (screenPoint.Y - _panOffset.Y) * (_zoom / prevZoom)
        );
    }

    /// <summary>
    /// Pans the view by the given delta in screen pixels.
    /// </summary>
    /// <param name="deltaX">Delta in the X direction.</param>
    /// <param name="deltaY">Delta in the Y direction.</param>
    public void PanBy(float deltaX, float deltaY)
    {
        _panOffset = new PointF(_panOffset.X + deltaX, _panOffset.Y + deltaY);
    }

    /// <summary>
    /// Apply the current transform to a Graphics object.
    /// This makes Graphics world coordinates follow: screen = world * zoom + pan.
    /// </summary>
    /// <param name="g">Graphics instance to modify.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public void ApplyTransform(Graphics g)
    {
        if (g == null) throw new ArgumentNullException(nameof(g));
        // Order matters: translate (pan) then scale (zoom) so that world * zoom + pan -> screen
        g.TranslateTransform(_panOffset.X, _panOffset.Y);
        g.ScaleTransform(_zoom, _zoom);
    }

    /// <summary>
    /// Converts a point from screen (pixel) coordinates to world (logical) coordinates.
    /// </summary>
    /// <param name="screenPoint">Point in screen pixels.</param>
    /// <returns>Point in world coordinates.</returns>
    public PointF ScreenToWorld(PointF screenPoint)
    {
        float worldX = (screenPoint.X - _panOffset.X) / _zoom;
        float worldY = (screenPoint.Y - _panOffset.Y) / _zoom;
        return new PointF(worldX, worldY);
    }

    /// <summary>
    /// Converts a point from world (logical) coordinates to screen (pixel) coordinates.
    /// </summary>
    /// <param name="worldPoint">Point in world coordinates.</param>
    /// <returns>Point in screen pixels.</returns>
    public PointF WorldToScreen(PointF worldPoint)
    {
        float screenX = worldPoint.X * _zoom + _panOffset.X;
        float screenY = worldPoint.Y * _zoom + _panOffset.Y;
        return new PointF(screenX, screenY);
    }

    /// <summary>
    /// Resets the view transform to default zoom and pan settings.
    /// </summary>
    public void ResetView()
    {
        _zoom = 1.0f;
        _panOffset = PointF.Empty;
    }

    #endregion
}