using System.Reflection;

namespace TerminalProCmA
{
    internal sealed class SplashForm : Form
    {
        private readonly Label _statusLabel;
        private readonly Label _versionLabel;
        private readonly PictureBox _logoBox;

        public SplashForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(4, 14, 43);
            ClientSize = new Size(760, 450);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            Padding = new Padding(20);

            Panel topAccent = new()
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FromArgb(0, 210, 255)
            };

            Panel bottomPanel = new()
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = Color.FromArgb(10, 24, 64),
                Location = new Point(20, 320),
                Size = new Size(720, 110)
            };

            _logoBox = new PictureBox
            {
                Location = new Point(20, 26),
                Size = new Size(720, 275),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            LoadSplashImage();

            Label appTag = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(146, 170, 218),
                Location = new Point(28, 16),
                Text = "@CmA2026"
            };

            Label statusCaption = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(136, 167, 220),
                Location = new Point(28, 42),
                Text = "STARTUP STATUS"
            };

            _statusLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(232, 239, 255),
                Location = new Point(28, 60),
                MaximumSize = new Size(500, 0),
                Text = "Initializing application..."
            };

            Version? version = Assembly.GetExecutingAssembly().GetName().Version;
            string versionText = version is null
                ? "Version"
                : $"Version {version.Major}.{version.Minor}.{Math.Max(0, version.Build)}";

            _versionLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(146, 170, 218),
                Location = new Point(28, 84),
                Text = versionText
            };

            Label waitHint = new()
            {
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(0, 210, 255),
                Location = new Point(588, 58),
                Text = "Please wait..."
            };

            bottomPanel.Controls.Add(appTag);
            bottomPanel.Controls.Add(statusCaption);
            bottomPanel.Controls.Add(_statusLabel);
            bottomPanel.Controls.Add(_versionLabel);
            bottomPanel.Controls.Add(waitHint);

            Controls.Add(topAccent);
            Controls.Add(_logoBox);
            Controls.Add(bottomPanel);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logoBox.Image?.Dispose();
            }

            base.Dispose(disposing);
        }

        public void SetStatus(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            _statusLabel.Text = text;
            _statusLabel.Refresh();
        }

        private void LoadSplashImage()
        {
            try
            {
                string? brandImagePath = ResolveBrandImagePath();
                if (!string.IsNullOrWhiteSpace(brandImagePath) && File.Exists(brandImagePath))
                {
                    using var stream = File.OpenRead(brandImagePath);
                    using var image = Image.FromStream(stream);
                    _logoBox.Image = new Bitmap(image);
                    return;
                }
            }
            catch
            {
                // Fall back to executable icon when the PNG cannot be loaded.
            }

            try
            {
                using var appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (appIcon is not null)
                {
                    _logoBox.Image = new Bitmap(appIcon.ToBitmap(), _logoBox.Size);
                }
            }
            catch
            {
                // Keep splash usable even if icon loading fails.
            }
        }

        private static string? ResolveBrandImagePath()
        {
            string baseDirectory = AppContext.BaseDirectory;
            string[] searchPaths =
            {
                Path.Combine(baseDirectory, "Assets", "TerminalProCmA.png"),
                Path.Combine(baseDirectory, "TerminalProCmA.png"),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "Assets", "TerminalProCmA.png"))
            };

            return searchPaths.FirstOrDefault(File.Exists);
        }
    }
}
