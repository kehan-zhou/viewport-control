using System.Drawing.Drawing2D;

namespace ViewportControl
{
    public partial class Viewport : UserControl
    {
        #region Fields

        private readonly ViewTransform _viewTransform = new ViewTransform();
        private bool _isPanning = false;
        private Point _lastMousePosition = Point.Empty;

        #endregion

        #region Properties

        public float Zoom
        {
            get => _viewTransform.Zoom;
            set
            {
                _viewTransform.Zoom = value;
                Invalidate();
                ViewChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public PointF PanOffset
        {
            get => _viewTransform.PanOffset;
        }

        #endregion

        #region Events

        /// <summary>
        /// Fires when the viewport requires rendering.
        /// Subscribe should draw in world coordinates.
        /// </summary>
        public event PaintEventHandler? Render;

        /// <summary>
        /// Fires when the view (zoom or pan) has changed.
        /// </summary>
        public event EventHandler? ViewChanged;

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
            return _viewTransform.ScreenToWorld(screenPoint);
        }

        /// <summary>
        /// Converts a point from world (logical) coordinates to screen (pixel) coordinates.
        /// </summary>
        /// <param name="worldPoint">The point in world coordinates to convert.</param>
        /// <returns>The corresponding point in screen cpprdinates.</returns>
        public PointF WorldToScreen(PointF worldPoint)
        {
            return _viewTransform.WorldToScreen(worldPoint);
        }

        /// <summary>
        /// Resets the viewport to default zoom and pan settings.
        /// </summary>
        public void ResetView()
        {
            _viewTransform.ResetView();
            Invalidate();
            ViewChanged?.Invoke(this, EventArgs.Empty);
        }

        #endregion

        #region Event Handlers

        private void Viewport_MouseWheel(object sender, MouseEventArgs e)
        {
            float zoomFactor = e.Delta > 0 ? 1.1f : 0.9f;
            _viewTransform.ZoomAt(e.Location, zoomFactor);
            Invalidate();
            ViewChanged?.Invoke(this, EventArgs.Empty);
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
            if (e.Button == MouseButtons.Middle)
            {
                StopPanning();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            _viewTransform.ApplyTransform(e.Graphics);
            Render?.Invoke(this, e);
        }

        #endregion

        #region Private Helpers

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
            var dx = currentPosition.X - _lastMousePosition.X;
            var dy = currentPosition.Y - _lastMousePosition.Y;
            _viewTransform.PanBy(dx, dy);
            _lastMousePosition = currentPosition;
            Invalidate();
            ViewChanged?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}
