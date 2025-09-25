using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace Calendar
{
    public partial class Form1 : Form
    {
        // data model
        enum RecurrenceType { None, Weekly, Monthly, Yearly }

        class CalendarEvent
        {
            public string Title { get; set; } = "Untitled";
            public DateTime Start { get; set; }
            public DateTime End { get; set; }
            public string Category { get; set; } = "General";

            [JsonConverter(typeof(JsonStringEnumConverter))]
            public RecurrenceType Recurrence { get; set; } = RecurrenceType.None;
        }

        // fields 
        private readonly string _dataFile = "events.json";
        private List<CalendarEvent> _events = new();
        private DateTime _monthCursor = DateTime.Today;
        private DateTime? _selectedDate = null;

        private readonly Dictionary<string, Color> _catColors = new()
        {
            ["General"]  = Color.LightGray,
            ["Work"]     = Color.LightBlue,
            ["Personal"] = Color.LightGreen,
            ["Family"]   = Color.LightSalmon
        };

        public Form1()
        {
            InitializeComponent();

            // initial UI state
            btnDelete.Enabled = false;
            addPanel.Visible  = false;
            lblAddError.Text  = string.Empty;
            lblSelected.Text  = "Select a date to see details.";

            LoadEvents();
            BuildGrid();
            DrawMonth();
            UpdateDetailsPanel();
        }

        // grid helpers 
        private void BuildGrid()
        {
            calendarGrid.Columns.Clear();
            for (int i = 0; i < 7; i++)
                calendarGrid.Columns.Add(i.ToString(), string.Empty);

            calendarGrid.Rows.Clear();
            for (int r = 0; r < 6; r++) calendarGrid.Rows.Add();

            // show weekday headers (Sun..Sat for minimal change to DayOfWeek indexing)
            string[] headers = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames;
            // Ensure Sunday-first to match DayOfWeek (0 = Sunday)
            // Some cultures are Monday-first; map explicitly to Sunday-first order
            var sundayFirst = new[]
            {
                headers[(int)DayOfWeek.Sunday],
                headers[(int)DayOfWeek.Monday],
                headers[(int)DayOfWeek.Tuesday],
                headers[(int)DayOfWeek.Wednesday],
                headers[(int)DayOfWeek.Thursday],
                headers[(int)DayOfWeek.Friday],
                headers[(int)DayOfWeek.Saturday]
            };
            for (int i = 0; i < 7; i++)
                calendarGrid.Columns[i].HeaderText = sundayFirst[i];

            calendarGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            calendarGrid.ColumnHeadersVisible = true;
            calendarGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            calendarGrid.RowTemplate.Height = 52;
            calendarGrid.ReadOnly = true;
            calendarGrid.MultiSelect = false;
            calendarGrid.ClearSelection();
        }

        private void DrawMonth()
        {
            Text = $"Calendar — {_monthCursor:MMMM yyyy}";

            // wipe grid
            foreach (DataGridViewRow row in calendarGrid.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = string.Empty;
                    cell.Style.BackColor = Color.White;
                    cell.ToolTipText = string.Empty;
                }

            // lay out day numbers
            var first = new DateTime(_monthCursor.Year, _monthCursor.Month, 1);
            int startCol = (int)first.DayOfWeek;                   // Sunday=0
            int days = DateTime.DaysInMonth(_monthCursor.Year, _monthCursor.Month);

            for (int d = 1; d <= days; d++)
            {
                int idx = startCol + d - 1;
                int row = idx / 7;
                int col = idx % 7;
                calendarGrid.Rows[row].Cells[col].Value = d.ToString();
            }

            // collect categories per day for coloring & indicators
            var dayCategories = new Dictionary<int, HashSet<string>>(); // key = day (1..days)
            var dayTitles     = new Dictionary<int, List<string>>();

            foreach (var ev in _events)
            {
                foreach (var occ in Occurrences(ev))
                {
                    if (occ.Year == _monthCursor.Year && occ.Month == _monthCursor.Month)
                    {
                        int day = occ.Day;
                        if (day < 1 || day > days) continue; // safety

                        // accumulate categories
                        if (!dayCategories.TryGetValue(day, out var set))
                        {
                            set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            dayCategories[day] = set;
                        }
                        set.Add(ev.Category ?? "General");

                        // accumulate titles
                        if (!dayTitles.TryGetValue(day, out var list))
                        {
                            list = new List<string>();
                            dayTitles[day] = list;
                        }
                        list.Add($"{ev.Title} ({ev.Category})");
                    }
                }
            }

            // paint days based on categories and add simple multi-kind indicator
            for (int d = 1; d <= days; d++)
            {
                int idx = startCol + d - 1;
                int row = idx / 7;
                int col = idx % 7;
                var cell = calendarGrid.Rows[row].Cells[col];

                if (dayCategories.TryGetValue(d, out var cats) && cats.Count > 0)
                {
                    if (cats.Count == 1)
                    {
                        var cat = cats.First();
                        cell.Style.BackColor = _catColors.GetValueOrDefault(cat, Color.LightGray);
                    }
                    else
                    {
                        // multiple categories -> neutral highlight + "(n)" indicator
                        cell.Style.BackColor = Color.Khaki;
                        string baseText = cell.Value?.ToString() ?? d.ToString();
                        cell.Value = $"{baseText} ({cats.Count})";
                    }
                }

                // tooltip with event titles for convenience (no modal popup)
                if (dayTitles.TryGetValue(d, out var titles) && titles.Count > 0)
                    cell.ToolTipText = string.Join(Environment.NewLine, titles);
            }
        }

        private IEnumerable<DateTime> Occurrences(CalendarEvent ev)
        {
            if (ev.Recurrence == RecurrenceType.None)
            {
                yield return ev.Start.Date;
                yield break;
            }

            DateTime date  = ev.Start.Date;
            DateTime until = _monthCursor.AddMonths(2); // enough horizon to cover neighboring months

            while (date <= until)
            {
                yield return date;
                date = ev.Recurrence switch
                {
                    RecurrenceType.Weekly  => date.AddDays(7),
                    RecurrenceType.Monthly => date.AddMonths(1),
                    RecurrenceType.Yearly  => date.AddYears(1),
                    _ => date.AddDays(1)
                };
            }
        }

        // persistence (robust)
        private void LoadEvents()
        {
            _events = new List<CalendarEvent>();
            if (!File.Exists(_dataFile)) return;

            try
            {
                string json = File.ReadAllText(_dataFile);
                var opts = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                _events = JsonSerializer.Deserialize<List<CalendarEvent>>(json, opts) ?? new();
            }
            catch (Exception ex)
            {
                // quarantine bad file and continue with an empty set
                try
                {
                    var quarantine = $"events_corrupt_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                    File.Move(_dataFile, quarantine);
                }
                catch { /* ignore move errors */ }

                MessageBox.Show(
                    "Your events file was unreadable and has been quarantined. " +
                    "Starting with an empty calendar.\n\nDetails:\n" + ex.Message,
                    "Events file problem",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                _events = new List<CalendarEvent>();
            }
        }

        private void SaveEvents()
        {
            try
            {
                string json = JsonSerializer.Serialize(_events, new JsonSerializerOptions { WriteIndented = true });
                // write atomically
                string tmp = Path.GetTempFileName();
                File.WriteAllText(tmp, json);
                File.Copy(tmp, _dataFile, overwrite: true);
                File.Delete(tmp);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to save events. Your recent changes may not be persisted.\n\nDetails:\n" + ex.Message,
                    "Save error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //UI handlers
        private void btnPrev_Click(object sender, EventArgs e)
        {
            _monthCursor = _monthCursor.AddMonths(-1);
            DrawMonth();
            UpdateDetailsPanel();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _monthCursor = _monthCursor.AddMonths(1);
            DrawMonth();
            UpdateDetailsPanel();
        }

        private void btnAdd_Click(object sender, EventArgs e) => AddEventDialog(); // preserves your method name

        private void calendarGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var txt = calendarGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
            if (string.IsNullOrWhiteSpace(txt)) return;

            // extract day number at start of cell text (handles "(n)" suffix)
            int day = 0;
            for (int i = 0; i < txt.Length && char.IsDigit(txt[i]); i++)
            {
                day = day * 10 + (txt[i] - '0');
            }
            if (day <= 0) return;

            _selectedDate = new DateTime(_monthCursor.Year, _monthCursor.Month, day);
            btnDelete.Enabled = true;
            UpdateDetailsPanel();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDate == null) return;

            var list = _events.Where(ev => Occurrences(ev).Any(o => o.Date == _selectedDate.Value))
                              .ToList();
            if (list.Count == 0) return;

            using var dlg = new Form
            {
                Text = $"Delete events — {_selectedDate:dddd, dd MMM yyyy}",
                Width = 350,
                Height = 300,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent
            };

            var lb = new ListBox
            {
                Dock = DockStyle.Fill,
                DataSource = list,
                DisplayMember = nameof(CalendarEvent.Title)
            };

            var delBtn = new Button { Text = "Delete selected", Dock = DockStyle.Bottom };
            delBtn.Click += (_, __) =>
            {
                if (lb.SelectedItem is CalendarEvent ev)
                {
                    if (MessageBox.Show($"Delete \"{ev.Title}\"?", "Confirm",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _events.Remove(ev);
                        SaveEvents();
                        DrawMonth();
                        UpdateDetailsPanel();
                        lb.DataSource = _events.Where(e2 => Occurrences(e2).Any(o => o.Date == _selectedDate.Value))
                                               .ToList();
                        if (lb.Items.Count == 0) dlg.Close();
                    }
                }
            };

            dlg.Controls.Add(lb);
            dlg.Controls.Add(delBtn);
            dlg.ShowDialog(this);
        }

        // "AddEventDialog" now reuses the main window bottom panel (no popups)
        private void AddEventDialog()
        {
            lblAddError.Text = string.Empty;

            if (_selectedDate == null)
            {
                // non-modal notice in the details panel area
                addPanel.Visible = false;
                lblSelected.Text = "Select a date above to add an event.";
                return;
            }

            // prefill fields
            titleInput.Text = string.Empty;
            catInput.SelectedItem = _catColors.Keys.First();
            recurInput.SelectedItem = RecurrenceType.None;

            addPanel.Visible = true;
            titleInput.Focus();
        }

        // details panel refresh
        private void UpdateDetailsPanel()
        {
            lstEvents.Items.Clear();

            if (_selectedDate == null)
            {
                lblSelected.Text = "Select a date to see details.";
                addPanel.Visible = false;
                return;
            }

            lblSelected.Text = _selectedDate.Value.ToString("dddd, dd MMM yyyy");
            var todays = _events.Where(ev => Occurrences(ev).Any(o => o.Date == _selectedDate.Value))
                                .OrderBy(ev => ev.Title, StringComparer.CurrentCultureIgnoreCase)
                                .ToList();

            if (todays.Count == 0)
            {
                lstEvents.Items.Add("(No events)");
            }
            else
            {
                foreach (var ev in todays)
                    lstEvents.Items.Add($"{ev.Title} — {ev.Category} — {ev.Recurrence}");
            }
        }

        // Add panel save handler (wired in InitializeComponent)
        private void btnSaveEvent_Click(object? sender, EventArgs e)
        {
            lblAddError.Text = string.Empty;
            if (_selectedDate == null)
            {
                lblAddError.Text = "Please pick a date in the calendar first.";
                return;
            }

            string title = (titleInput.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                lblAddError.Text = "Title is required.";
                titleInput.Focus();
                return;
            }

            string category = (catInput.SelectedItem as string) ?? "General";
            if (!_catColors.ContainsKey(category)) category = "General";

            var recurrence = recurInput.SelectedItem is RecurrenceType rt ? rt : RecurrenceType.None;

            var ev = new CalendarEvent
            {
                Title      = title,
                Start      = _selectedDate.Value.Date,
                End        = _selectedDate.Value.Date,
                Category   = category,
                Recurrence = recurrence
            };

            _events.Add(ev);
            SaveEvents();
            DrawMonth();
            UpdateDetailsPanel();

            // reset add form
            addPanel.Visible = false;
            titleInput.Text = string.Empty;
        }
    }
}
