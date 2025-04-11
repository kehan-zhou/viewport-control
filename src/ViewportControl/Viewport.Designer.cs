namespace ViewportControl
{
    partial class Viewport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // Viewport
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            DoubleBuffered = true;
            Name = "Viewport";
            Size = new Size(800, 450);
            MouseDown += Viewport_MouseDown;
            MouseMove += Viewport_MouseMove;
            MouseUp += Viewport_MouseUp;
            MouseWheel += Viewport_MouseWheel;
            ResumeLayout(false);
        }

        #endregion
    }
}
