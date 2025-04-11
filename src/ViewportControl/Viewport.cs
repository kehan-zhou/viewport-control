namespace ViewportControl
{
    public partial class Viewport : UserControl
    {
        #region Fields

        private float _zoom = 1.0f;
        private PointF _panOffset = PointF.Empty;
        private bool _isPanning = false;
        private Point _lastMousePosition;

        private const float MinZoom = 0.1f;
        private const float MaxZoom = 10.0f;

        #endregion

        #region Properties

        /// <summary>
        /// Gets to sets the current zoom level of the viewport.
        /// </summary>
        public float Zoom
        {
            get => _zoom;
            set => SetZoom(value);
        }

        /// <summary>
        /// Gets the current pan offset of the viewport.
        /// </summary>
        public PointF PanOffset => _panOffset;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when custom rendering is requested.
        /// </summary>
        public event PaintEventHandler? Render;

        #endregion

        #region Constructors

        public Viewport()
        {
            InitializeComponent();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Converts a point from screen (pixel) coordinates to world (logical) coordinates.
        /// </summary>
        /// <param name="screenPoint">The point in screen coordinates to convert.</param>
        /// <returns>The corresponding point in world coordinates.</returns>
        public PointF ScreenToWorld(Point screenPoint)
        {
            float worldX = (screenPoint.X - _panOffset.X) / _zoom;
            float worldY = (screenPoint.Y - _panOffset.Y) / _zoom;
            return new PointF(worldX, worldY);
        }

        /// <summary>
        /// Converts a point from world (logical) coordinates to screen (pixel) coordinates.
        /// </summary>
        /// <param name="worldPoint">The point in world coordinates to convert.</param>
        /// <returns>The corresponding point in screen cpprdinates.</returns>
        public PointF WorldToScreen(PointF worldPoint)
        {
            float screenX = worldPoint.X * _zoom + _panOffset.X;
            float screenY = worldPoint.Y * _zoom + _panOffset.Y;
            return new PointF(screenX, screenY);
        }

        /// <summary>
        /// Resets the viewport to default zoom and pan settings.
        /// </summary>
        public void ResetView()
        {
            _zoom = 1.0f;
            _panOffset = PointF.Empty;
            Invalidate();
        }

        #endregion

        #region Event Handlers

        private void Viewport_MouseWheel(object sender, MouseEventArgs e)
        {
            AdjustZoom(e.Location, e.Delta > 0 ? 1.1f : 0.9f);
        }

        private void Viewport_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
                StartPanning(e.Location);
        }

        private void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isPanning)
                PerformPanning(e.Location);
        }

        private void Viewport_MouseUp(object sender, MouseEventArgs e)
        {
            StopPanning();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ApplyTransformations(e.Graphics);
            Render?.Invoke(this, e);
        }

        #endregion

        #region Private Helpers

        private void SetZoom(float value)
        {
            float clamped = Math.Clamp(value, MinZoom, MaxZoom);
            if (Math.Abs(_zoom - clamped) > 0.0001f)
            {
                _zoom = clamped;
                Invalidate();
            }
        }

        private void AdjustZoom(Point mousePosition, float zoomFactor)
        {
            float prevZoom = _zoom;
            Zoom *= zoomFactor;

            if (Math.Abs(_zoom - prevZoom) > float.Epsilon)
            {
                float deltaZoom = _zoom - prevZoom;
                _panOffset = new PointF(
                    _panOffset.X - (mousePosition.X - _panOffset.X) * deltaZoom / prevZoom,
                    _panOffset.Y - (mousePosition.Y - _panOffset.Y) * deltaZoom / prevZoom
                    );
                Invalidate();
            }
        }

        private void ApplyTransformations(Graphics graphics)
        {
            graphics.ScaleTransform(_zoom, _zoom);
            graphics.TranslateTransform(_panOffset.X / _zoom, _panOffset.Y / _zoom);
        }

        private void StartPanning(Point startPoint)
        {
            _isPanning = true;
            _lastMousePosition = startPoint;
            Cursor = Cursors.Hand;
        }

        private void StopPanning()
        {
            _isPanning = false;
            Cursor = Cursors.Default;
        }

        private void PerformPanning(Point currentPosition)
        {
            var delta = new PointF(currentPosition.X - _lastMousePosition.X, currentPosition.Y - _lastMousePosition.Y);
            _panOffset = new PointF(_panOffset.X + delta.X, _panOffset.Y + delta.Y);
            _lastMousePosition = currentPosition;
            Invalidate();
        }

        #endregion
    }
}
