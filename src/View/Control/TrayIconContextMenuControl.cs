using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinMemoryCleaner
{
    /// <summary>
    /// Tray Icon Context Menu Control
    /// </summary>
    /// <seealso cref="ContextMenuStrip" />
    public sealed class TrayIconContextMenuControl : ContextMenuStrip
    {
        private readonly Font _menuFont;

        /// <summary>
        /// Initializes a new instance of the <see cref="TrayIconContextMenuControl" /> class.
        /// </summary>
        public TrayIconContextMenuControl()
        {
            _menuFont = new Font("Segoe UI", 9.25F, FontStyle.Regular, GraphicsUnit.Point);
            Font = _menuFont;
            Padding = new Padding(5);
            Renderer = new ToolStripRenderer();
            ShowCheckMargin = false;
            ShowImageMargin = false;

            ApplyThemeColors();
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="TrayIconContextMenuControl" /> and optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing && _menuFont != null)
            {
                _menuFont.Dispose();
            }
        }

        /// <summary>
        /// Raises the <see cref="Control.HandleCreated" /> event and applies native DWM window attributes.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs" /> that contains the event data.</param>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyNativeChrome();
        }

        /// <summary>
        /// Raises the <see cref="ToolStripDropDown.Opening" /> event and refreshes theme colors dynamically.
        /// </summary>
        /// <param name="e">A <see cref="CancelEventArgs" /> that contains the event data.</param>
        protected override void OnOpening(CancelEventArgs e)
        {
            ApplyThemeColors();
            ApplyNativeChrome();
            base.OnOpening(e);
        }

        private void ApplyThemeColors()
        {
            BackColor = ThemeManager.SecondaryBackgroundColor;
            ForeColor = ThemeManager.SecondaryForegroundColor;
        }

        private void ApplyNativeChrome()
        {
            if (!IsHandleCreated)
                return;

            try
            {
                var windowCornerPreference = Constants.Windows.DesktopWindowManager.Value.WindowCornerPreferenceRound;
                NativeMethods.DwmSetWindowAttribute(Handle, Constants.Windows.DesktopWindowManager.Attribute.WindowCornerPreference, ref windowCornerPreference, sizeof(int));

                var borderColor = ColorTranslator.ToWin32(GetBorderColor());
                NativeMethods.DwmSetWindowAttribute(Handle, Constants.Windows.DesktopWindowManager.Attribute.BorderColor, ref borderColor, sizeof(int));
            }
            catch
            {
                // Optional on older Windows releases.
            }
        }

        /// <summary>
        /// Gets the border color matching the main window theme.
        /// </summary>
        /// <returns>Border color for consistency with main window</returns>
        private static Color GetBorderColor()
        {
            return ThemeManager.PrimaryBorderColor;
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));

            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// Tool Strip Renderer
        /// </summary>
        /// <seealso cref="ToolStripProfessionalRenderer" />
        public class ToolStripRenderer : ToolStripProfessionalRenderer
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ToolStripRenderer" /> class.
            /// </summary>
            public ToolStripRenderer()
                : base(new ToolStripColorTable())
            {
                RoundedEdges = true;
            }

            /// <summary>
            /// Renders the menu item text using the active theme palette.
            /// </summary>
            /// <param name="e">A <see cref="T:System.Windows.Forms.ToolStripItemTextRenderEventArgs" /> that contains the event data.</param>
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item != null)
                {
                    e.TextColor = !e.Item.Enabled
                        ? Color.FromArgb(120, ThemeManager.SecondaryForegroundColor)
                        : e.Item.Selected
                            ? ThemeManager.AccentColor
                            : ThemeManager.SecondaryForegroundColor;
                }

                base.OnRenderItemText(e);
            }

            /// <summary>
            /// Renders a rounded pill highlight behind hovered or selected menu items.
            /// </summary>
            /// <param name="e">A <see cref="T:System.Windows.Forms.ToolStripItemRenderEventArgs" /> that contains the event data.</param>
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item == null || !e.Item.Selected || !e.Item.Enabled)
                    return;

                var rect = new Rectangle(3, 1, Math.Max(1, e.Item.Width - 7), Math.Max(1, e.Item.Height - 3));
                var previousMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                try
                {
                    var accent = ThemeManager.AccentColor;

                    using (var path = CreateRoundedRectangle(rect, 4))
                    using (var fill = new SolidBrush(Color.FromArgb(32, accent)))
                    using (var border = new Pen(Color.FromArgb(68, accent), 1F))
                    {
                        e.Graphics.FillPath(fill, path);
                        e.Graphics.DrawPath(border, path);
                    }
                }
                finally
                {
                    e.Graphics.SmoothingMode = previousMode;
                }
            }

            /// <summary>
            /// Renders a subtle 1px inset horizontal separator line.
            /// </summary>
            /// <param name="e">A <see cref="T:System.Windows.Forms.ToolStripSeparatorRenderEventArgs" /> that contains the event data.</param>
            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                var toolStripSeparator = e.Item as ToolStripSeparator;

                if (toolStripSeparator == null)
                {
                    base.OnRenderSeparator(e);
                    return;
                }

                using (var pen = new Pen(GetBorderColor(), 1F))
                {
                    var y = toolStripSeparator.Height / 2;
                    var right = Math.Max(8, toolStripSeparator.Width - 8);
                    e.Graphics.DrawLine(pen, 8, y, right, y);
                }
            }

            /// <summary>
            /// ToolStrip Color Table
            /// </summary>
            /// <seealso cref="ProfessionalColorTable" />
            public class ToolStripColorTable : ProfessionalColorTable
            {
                /// <summary>
                /// Gets the color that is the border color to use on a <see cref="T:System.Windows.Forms.MenuStrip" />.
                /// </summary>
                public override Color MenuBorder
                {
                    get { return GetBorderColor(); }
                }

                /// <summary>
                /// Gets the starting color of the gradient used when a top-level ToolStripMenuItem is pressed down.
                /// </summary>
                public override Color MenuItemPressedGradientBegin
                {
                    get { return Color.Transparent; }
                }

                /// <summary>
                /// Gets the end color of the gradient used when a top-level ToolStripMenuItem is pressed down.
                /// </summary>
                public override Color MenuItemPressedGradientEnd
                {
                    get { return Color.Transparent; }
                }

                /// <summary>
                /// Gets the solid color to use when the menu item is selected.
                /// </summary>
                public override Color MenuItemSelected
                {
                    get { return Color.Transparent; }
                }

                /// <summary>
                /// Gets the starting color of the gradient used when the ToolStripMenuItem is selected.
                /// </summary>
                public override Color MenuItemSelectedGradientBegin
                {
                    get { return Color.Transparent; }
                }

                /// <summary>
                /// Gets the end color of the gradient used when the ToolStripMenuItem is selected.
                /// </summary>
                public override Color MenuItemSelectedGradientEnd
                {
                    get { return Color.Transparent; }
                }
            }
        }
    }
}
