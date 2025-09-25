using System.Windows.Forms;

namespace Calendar
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView calendarGrid;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.FlowLayoutPanel topBar;

        // NEW UI for non-modal details & inline add (kept simple and named clearly)
        private System.Windows.Forms.Panel detailsPanel;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.ListBox lstEvents;
        private System.Windows.Forms.Panel addPanel;
        private System.Windows.Forms.TextBox titleInput;
        private System.Windows.Forms.ComboBox catInput;
        private System.Windows.Forms.ComboBox recurInput;
        private System.Windows.Forms.Button btnSaveEvent;
        private System.Windows.Forms.Label lblAddError;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // controls 
            this.calendarGrid = new System.Windows.Forms.DataGridView();
            this.btnPrev      = new System.Windows.Forms.Button();
            this.btnNext      = new System.Windows.Forms.Button();
            this.btnAdd       = new System.Windows.Forms.Button();
            this.btnDelete    = new System.Windows.Forms.Button();
            this.topBar       = new System.Windows.Forms.FlowLayoutPanel();

            this.detailsPanel = new System.Windows.Forms.Panel();
            this.lblSelected  = new System.Windows.Forms.Label();
            this.lstEvents    = new System.Windows.Forms.ListBox();
            this.addPanel     = new System.Windows.Forms.Panel();
            this.titleInput   = new System.Windows.Forms.TextBox();
            this.catInput     = new System.Windows.Forms.ComboBox();
            this.recurInput   = new System.Windows.Forms.ComboBox();
            this.btnSaveEvent = new System.Windows.Forms.Button();
            this.lblAddError  = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.calendarGrid)).BeginInit();
            this.topBar.SuspendLayout();
            this.detailsPanel.SuspendLayout();
            this.addPanel.SuspendLayout();
            this.SuspendLayout();

            // calendarGrid 
            this.calendarGrid.AllowUserToAddRows = false;
            this.calendarGrid.AllowUserToDeleteRows = false;
            this.calendarGrid.AllowUserToResizeRows = false;
            this.calendarGrid.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.calendarGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calendarGrid.Location = new System.Drawing.Point(0, 40);
            this.calendarGrid.MultiSelect = false;
            this.calendarGrid.Name = "calendarGrid";
            this.calendarGrid.RowHeadersVisible = false;
            this.calendarGrid.RowTemplate.Height = 29;
            this.calendarGrid.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.calendarGrid.Size = new System.Drawing.Size(800, 340);
            this.calendarGrid.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(this.calendarGrid_CellClick);

            // btnPrev 
            this.btnPrev.Location = new System.Drawing.Point(3, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(38, 29);
            this.btnPrev.Text = "<";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);

            // btnNext 
            this.btnNext.Location = new System.Drawing.Point(47, 3);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(38, 29);
            this.btnNext.Text = ">";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // btnAdd 
            this.btnAdd.Location = new System.Drawing.Point(91, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(94, 29);
            this.btnAdd.Text = "Add event";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnDelete 
            this.btnDelete.Location = new System.Drawing.Point(191, 3);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 29);
            this.btnDelete.Text = "Delete event";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Enabled = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // topBar 
            this.topBar.Controls.Add(this.btnPrev);
            this.topBar.Controls.Add(this.btnNext);
            this.topBar.Controls.Add(this.btnAdd);
            this.topBar.Controls.Add(this.btnDelete);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(800, 40);

            // detailsPanel (bottom area for details + inline add)
            this.detailsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.detailsPanel.Location = new System.Drawing.Point(0, 380);
            this.detailsPanel.Name = "detailsPanel";
            this.detailsPanel.Size = new System.Drawing.Size(800, 70);

            // lblSelected
            this.lblSelected.AutoSize = true;
            this.lblSelected.Location = new System.Drawing.Point(10, 8);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(164, 20);
            this.lblSelected.Text = "Select a date to see details.";

            // lstEvents
            this.lstEvents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                                    | System.Windows.Forms.AnchorStyles.Right)));
            this.lstEvents.Location = new System.Drawing.Point(10, 32);
            this.lstEvents.Name = "lstEvents";
            this.lstEvents.Size = new System.Drawing.Size(450, 24);

            // addPanel
            this.addPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addPanel.Location = new System.Drawing.Point(470, 5);
            this.addPanel.Name = "addPanel";
            this.addPanel.Size = new System.Drawing.Size(320, 60);

            // titleInput
            this.titleInput.PlaceholderText = "Title";
            this.titleInput.Location = new System.Drawing.Point(0, 0);
            this.titleInput.Name = "titleInput";
            this.titleInput.Size = new System.Drawing.Size(120, 27);

            // catInput
            this.catInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.catInput.Location = new System.Drawing.Point(126, 0);
            this.catInput.Name = "catInput";
            this.catInput.Size = new System.Drawing.Size(90, 28);

            // recurInput
            this.recurInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.recurInput.Location = new System.Drawing.Point(220, 0);
            this.recurInput.Name = "recurInput";
            this.recurInput.Size = new System.Drawing.Size(95, 28);

            // btnSaveEvent
            this.btnSaveEvent.Location = new System.Drawing.Point(0, 31);
            this.btnSaveEvent.Name = "btnSaveEvent";
            this.btnSaveEvent.Size = new System.Drawing.Size(100, 27);
            this.btnSaveEvent.Text = "Save";
            this.btnSaveEvent.UseVisualStyleBackColor = true;
            this.btnSaveEvent.Click += new System.EventHandler(this.btnSaveEvent_Click);

            // lblAddError
            this.lblAddError.AutoSize = true;
            this.lblAddError.ForeColor = System.Drawing.Color.Maroon;
            this.lblAddError.Location = new System.Drawing.Point(106, 35);
            this.lblAddError.Name = "lblAddError";
            this.lblAddError.Size = new System.Drawing.Size(0, 20);

            // compose panels
            this.addPanel.Controls.Add(this.titleInput);
            this.addPanel.Controls.Add(this.catInput);
            this.addPanel.Controls.Add(this.recurInput);
            this.addPanel.Controls.Add(this.btnSaveEvent);
            this.addPanel.Controls.Add(this.lblAddError);

            this.detailsPanel.Controls.Add(this.lblSelected);
            this.detailsPanel.Controls.Add(this.lstEvents);
            this.detailsPanel.Controls.Add(this.addPanel);

            // Form1 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.calendarGrid);
            this.Controls.Add(this.detailsPanel);
            this.Controls.Add(this.topBar);
            this.Name = "Form1";
            this.Text = "Calendar";

            // populate static combo data now that controls exist
            this.Load += (s, e) =>
            {
                // categories from your color map
                this.catInput.Items.Clear();
                this.catInput.Items.AddRange(new object[] { "General", "Work", "Personal", "Family" });
                this.catInput.SelectedIndex = 0;
                
                // recurrence from enum
                this.recurInput.Items.Clear();
                recurInput.DataSource = Enum.GetValues(typeof(RecurrenceType));
                this.recurInput.SelectedItem = RecurrenceType.None;
            };

            ((System.ComponentModel.ISupportInitialize)(this.calendarGrid)).EndInit();
            this.topBar.ResumeLayout(false);
            this.detailsPanel.ResumeLayout(false);
            this.detailsPanel.PerformLayout();
            this.addPanel.ResumeLayout(false);
            this.addPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
