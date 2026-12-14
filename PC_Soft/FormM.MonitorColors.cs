using System.ComponentModel;
using System.Globalization;

namespace TerminalProCmA
{
    public partial class FormM
    {
        private static readonly Color[] DefaultMonitorKeywordColors =
        [
            Color.Firebrick,
            Color.RoyalBlue,
            Color.ForestGreen,
            Color.DarkOrange,
            Color.MediumVioletRed,
            Color.SaddleBrown
        ];

        private readonly BindingList<MonitorKeywordColorRuleModel> _monitorKeywordColorRules = [];
        private DataGridView? _monitorKeywordColorGrid;
        private TableLayoutPanel? _monitorKeywordColorPanelLayout;
        private int _nextMonitorKeywordColorIndex;

        private void InitializeMonitorKeywordColorPanel()
        {
            panelColorSet.Resize -= PanelColorSet_Resize;
            panelColorSet.Resize += PanelColorSet_Resize;
            panelColorSet.AutoScroll = false;

            panelColorSet.SuspendLayout();
            panelColorSet.Controls.Clear();

            TableLayoutPanel layout = new()
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Location = new Point(0, 0),
                Margin = new Padding(0),
                RowCount = 3
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel headerLayout = new()
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));

            Label titleLabel = new()
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point),
                Text = "RX keyword colors",
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button addButton = new()
            {
                Anchor = AnchorStyles.Right,
                AutoSize = false,
                Margin = new Padding(3, 4, 0, 4),
                Size = new Size(140, 32),
                Text = "Add Keyword",
                UseVisualStyleBackColor = true
            };
            addButton.Click -= BtnAddMonitorKeywordColor_Click;
            addButton.Click += BtnAddMonitorKeywordColor_Click;

            headerLayout.Controls.Add(titleLabel, 0, 0);
            headerLayout.Controls.Add(addButton, 1, 0);

            Label infoLabel = new()
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                ForeColor = SystemColors.GrayText,
                Margin = new Padding(3, 0, 3, 6),
                Text = "If more than one keyword matches an RX frame, only the first matching keyword from this list is used. Matching is case-insensitive and works on partial words too.",
                TextAlign = ContentAlignment.MiddleLeft
            };

            DataGridView grid = new()
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                DataSource = _monitorKeywordColorRules,
                Dock = DockStyle.Fill,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            DataGridViewTextBoxColumn keywordColumn = new()
            {
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DataPropertyName = nameof(MonitorKeywordColorRuleModel.Keyword),
                HeaderText = "Keyword",
                MinimumWidth = 120
            };

            DataGridViewTextBoxColumn colorColumn = new()
            {
                HeaderText = "Color",
                Name = "ColorColumn",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = 140
            };

            DataGridViewButtonColumn deleteColumn = new()
            {
                HeaderText = string.Empty,
                Name = "DeleteColumn",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 80
            };

            grid.Columns.Add(keywordColumn);
            grid.Columns.Add(colorColumn);
            grid.Columns.Add(deleteColumn);
            grid.CellClick -= MonitorKeywordColorGrid_CellClick;
            grid.CellClick += MonitorKeywordColorGrid_CellClick;
            grid.CellFormatting -= MonitorKeywordColorGrid_CellFormatting;
            grid.CellFormatting += MonitorKeywordColorGrid_CellFormatting;
            grid.CellValidating -= MonitorKeywordColorGrid_CellValidating;
            grid.CellValidating += MonitorKeywordColorGrid_CellValidating;

            layout.Controls.Add(headerLayout, 0, 0);
            layout.Controls.Add(infoLabel, 0, 1);
            layout.Controls.Add(grid, 0, 2);

            panelColorSet.Controls.Add(layout);
            panelColorSet.ResumeLayout();

            _monitorKeywordColorPanelLayout = layout;
            _monitorKeywordColorGrid = grid;
            UpdateMonitorKeywordColorPanelLayout();
        }

        private void BtnAddMonitorKeywordColor_Click(object? sender, EventArgs e)
        {
            MonitorKeywordColorRuleModel newRule = new()
            {
                Keyword = string.Empty,
                ColorArgb = GetNextDefaultMonitorKeywordColor().ToArgb()
            };

            _monitorKeywordColorRules.Add(newRule);

            if (_monitorKeywordColorGrid is not null)
            {
                int rowIndex = _monitorKeywordColorRules.Count - 1;
                _monitorKeywordColorGrid.CurrentCell = _monitorKeywordColorGrid.Rows[rowIndex].Cells[0];
                _monitorKeywordColorGrid.BeginEdit(true);
            }
        }

        private void MonitorKeywordColorGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _monitorKeywordColorGrid is null || e.RowIndex >= _monitorKeywordColorRules.Count)
            {
                return;
            }

            MonitorKeywordColorRuleModel rule = _monitorKeywordColorRules[e.RowIndex];
            string columnName = _monitorKeywordColorGrid.Columns[e.ColumnIndex].Name;

            if (string.Equals(columnName, "DeleteColumn", StringComparison.Ordinal))
            {
                _monitorKeywordColorRules.RemoveAt(e.RowIndex);
                return;
            }

            if (!string.Equals(columnName, "ColorColumn", StringComparison.Ordinal))
            {
                return;
            }

            using ColorDialog colorDialog = new()
            {
                AllowFullOpen = true,
                FullOpen = true,
                Color = Color.FromArgb(rule.ColorArgb)
            };

            if (colorDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            rule.ColorArgb = colorDialog.Color.ToArgb();
            _monitorKeywordColorGrid.InvalidateRow(e.RowIndex);
        }

        private void MonitorKeywordColorGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_monitorKeywordColorGrid is null || e.RowIndex < 0 || e.RowIndex >= _monitorKeywordColorRules.Count)
            {
                return;
            }

            if (!string.Equals(_monitorKeywordColorGrid.Columns[e.ColumnIndex].Name, "ColorColumn", StringComparison.Ordinal))
            {
                return;
            }

            Color ruleColor = Color.FromArgb(_monitorKeywordColorRules[e.RowIndex].ColorArgb);
            if (e.CellStyle is null)
            {
                return;
            }

            e.Value = FormatMonitorKeywordColor(ruleColor);
            e.CellStyle.BackColor = ruleColor;
            e.CellStyle.SelectionBackColor = ruleColor;
            e.CellStyle.ForeColor = GetContrastColor(ruleColor);
            e.CellStyle.SelectionForeColor = GetContrastColor(ruleColor);
            e.FormattingApplied = true;
        }

        private void MonitorKeywordColorGrid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_monitorKeywordColorGrid is null || e.RowIndex < 0 || e.RowIndex >= _monitorKeywordColorRules.Count)
            {
                return;
            }

            if (!string.Equals(_monitorKeywordColorGrid.Columns[e.ColumnIndex].DataPropertyName, nameof(MonitorKeywordColorRuleModel.Keyword), StringComparison.Ordinal))
            {
                return;
            }

            string keyword = Convert.ToString(e.FormattedValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            _monitorKeywordColorRules[e.RowIndex].Keyword = keyword;
        }

        private List<MonitorKeywordColorRuleModel> CaptureMonitorKeywordColorRules()
        {
            return _monitorKeywordColorRules
                .Where(rule => !string.IsNullOrWhiteSpace(rule.Keyword))
                .Select(rule => new MonitorKeywordColorRuleModel
                {
                    Keyword = rule.Keyword.Trim(),
                    ColorArgb = rule.ColorArgb
                })
                .ToList();
        }

        private void ApplyMonitorKeywordColorRules(IEnumerable<MonitorKeywordColorRuleModel>? rules)
        {
            _monitorKeywordColorRules.Clear();

            if (rules is null)
            {
                return;
            }

            foreach (MonitorKeywordColorRuleModel rule in rules)
            {
                if (string.IsNullOrWhiteSpace(rule.Keyword))
                {
                    continue;
                }

                _monitorKeywordColorRules.Add(new MonitorKeywordColorRuleModel
                {
                    Keyword = rule.Keyword.Trim(),
                    ColorArgb = rule.ColorArgb
                });
            }
        }

        private Color ResolveRxMonitorEntryColor(string payload)
        {
            foreach (MonitorKeywordColorRuleModel rule in _monitorKeywordColorRules)
            {
                string keyword = rule.Keyword.Trim();
                if (keyword.Length == 0)
                {
                    continue;
                }

                if (payload.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Color.FromArgb(rule.ColorArgb);
                }
            }

            return SystemColors.WindowText;
        }

        private Color GetNextDefaultMonitorKeywordColor()
        {
            Color color = DefaultMonitorKeywordColors[_nextMonitorKeywordColorIndex % DefaultMonitorKeywordColors.Length];
            _nextMonitorKeywordColorIndex++;
            return color;
        }

        private static string FormatMonitorKeywordColor(Color color)
        {
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private static Color GetContrastColor(Color color)
        {
            double luminance = (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B);
            return luminance >= 140 ? Color.Black : Color.White;
        }

        private void PanelColorSet_Resize(object? sender, EventArgs e)
        {
            UpdateMonitorKeywordColorPanelLayout();
        }

        private void UpdateMonitorKeywordColorPanelLayout()
        {
            if (_monitorKeywordColorPanelLayout is null)
            {
                return;
            }

            _monitorKeywordColorPanelLayout.Size = panelColorSet.ClientSize;
        }
    }
}
