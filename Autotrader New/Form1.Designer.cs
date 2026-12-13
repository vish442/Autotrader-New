namespace Autotrader_tracker
{
    partial class Autotrader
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAutoRun = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.txtStatus = new System.Windows.Forms.RichTextBox();
            this.btnReadDb = new System.Windows.Forms.Button();
            this.gridRepeatListings = new System.Windows.Forms.DataGridView();
            this.btnOpenAutotrader = new System.Windows.Forms.Button();
            this.txtSelectedCar = new System.Windows.Forms.TextBox();
            this.btnPriceHistory = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridRepeatListings)).BeginInit();
            this.SuspendLayout();
            //
            // btnAutoRun
            //
            this.btnAutoRun.Location = new System.Drawing.Point(234, 63);
            this.btnAutoRun.Name = "btnAutoRun";
            this.btnAutoRun.Size = new System.Drawing.Size(166, 62);
            this.btnAutoRun.TabIndex = 0;
            this.btnAutoRun.Text = "AutoRun";
            this.btnAutoRun.UseVisualStyleBackColor = true;
            this.btnAutoRun.Click += new System.EventHandler(this.BtnAutoRun_Click);
            //
            // btnQuit
            //
            this.btnQuit.Location = new System.Drawing.Point(220, 165);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(219, 83);
            this.btnQuit.TabIndex = 1;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.BtnQuit_Click);
            //
            // txtStatus
            //
            this.txtStatus.Location = new System.Drawing.Point(1130, 63);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(115, 37);
            this.txtStatus.TabIndex = 9;
            this.txtStatus.Text = "";
            //
            // btnReadDb
            //
            this.btnReadDb.Location = new System.Drawing.Point(29, 63);
            this.btnReadDb.Name = "btnReadDb";
            this.btnReadDb.Size = new System.Drawing.Size(151, 62);
            this.btnReadDb.TabIndex = 3;
            this.btnReadDb.Text = "ReadDB";
            this.btnReadDb.UseVisualStyleBackColor = true;
            this.btnReadDb.Click += new System.EventHandler(this.BtnReadDb_Click);
            //
            // gridRepeatListings
            //
            this.gridRepeatListings.AllowUserToAddRows = false;
            this.gridRepeatListings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRepeatListings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRepeatListings.Location = new System.Drawing.Point(584, 141);
            this.gridRepeatListings.MultiSelect = false;
            this.gridRepeatListings.Name = "gridRepeatListings";
            this.gridRepeatListings.ReadOnly = true;
            this.gridRepeatListings.RowHeadersWidth = 51;
            this.gridRepeatListings.RowTemplate.Height = 24;
            this.gridRepeatListings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRepeatListings.Size = new System.Drawing.Size(1355, 423);
            this.gridRepeatListings.TabIndex = 5;
            this.gridRepeatListings.SelectionChanged += new System.EventHandler(this.GridRepeatListings_SelectionChanged);
            //
            // btnOpenAutotrader
            //
            this.btnOpenAutotrader.Location = new System.Drawing.Point(29, 165);
            this.btnOpenAutotrader.Name = "btnOpenAutotrader";
            this.btnOpenAutotrader.Size = new System.Drawing.Size(151, 46);
            this.btnOpenAutotrader.TabIndex = 6;
            this.btnOpenAutotrader.Text = "Open Autotrader";
            this.btnOpenAutotrader.UseVisualStyleBackColor = true;
            this.btnOpenAutotrader.Click += new System.EventHandler(this.BtnOpenAutotrader_Click);
            //
            // txtSelectedCar
            //
            this.txtSelectedCar.Location = new System.Drawing.Point(632, 41);
            this.txtSelectedCar.Multiline = true;
            this.txtSelectedCar.Name = "txtSelectedCar";
            this.txtSelectedCar.ReadOnly = true;
            this.txtSelectedCar.Size = new System.Drawing.Size(306, 84);
            this.txtSelectedCar.TabIndex = 10;
            //
            // btnPriceHistory
            //
            this.btnPriceHistory.Location = new System.Drawing.Point(29, 266);
            this.btnPriceHistory.Name = "btnPriceHistory";
            this.btnPriceHistory.Size = new System.Drawing.Size(151, 59);
            this.btnPriceHistory.TabIndex = 11;
            this.btnPriceHistory.Text = "Price history (Python)";
            this.btnPriceHistory.UseVisualStyleBackColor = true;
            this.btnPriceHistory.Click += new System.EventHandler(this.BtnPriceHistory_Click);
            //
            // Autotrader
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1992, 661);
            this.Controls.Add(this.btnPriceHistory);
            this.Controls.Add(this.txtSelectedCar);
            this.Controls.Add(this.btnOpenAutotrader);
            this.Controls.Add(this.gridRepeatListings);
            this.Controls.Add(this.btnReadDb);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAutoRun);
            this.Name = "Autotrader";
            this.Text = "Autotrader price tracker";
            ((System.ComponentModel.ISupportInitialize)(this.gridRepeatListings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAutoRun;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.RichTextBox txtStatus;
        private System.Windows.Forms.Button btnReadDb;
        private System.Windows.Forms.DataGridView gridRepeatListings;
        private System.Windows.Forms.Button btnOpenAutotrader;
        private System.Windows.Forms.TextBox txtSelectedCar;
        private System.Windows.Forms.Button btnPriceHistory;
    }
}
