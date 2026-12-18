namespace TurnOffTheLight_SELF_DEV
{
    partial class FormGame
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
            this.labelLevel = new System.Windows.Forms.Label();
            this.labelMoves = new System.Windows.Forms.Label();
            this.labelMin = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonRestart = new System.Windows.Forms.Button();
            this.buttonMenu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelLevel
            // 
            this.labelLevel.ForeColor = System.Drawing.Color.FromArgb(255, 212, 92);
            this.labelLevel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelLevel.Location = new System.Drawing.Point(0, 10);
            this.labelLevel.Name = "labelLevel";
            this.labelLevel.Size = new System.Drawing.Size(580, 50);
            this.labelLevel.TabIndex = 0;
            this.labelLevel.Text = "Уровень 1";
            this.labelLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelLevel.Click += new System.EventHandler(this.labelLevel_Click);
            // 
            // labelMoves
            // 
            this.labelMoves.ForeColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.labelMoves.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelMoves.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMoves.Location = new System.Drawing.Point(80, 65);
            this.labelMoves.Name = "labelMoves";
            this.labelMoves.Size = new System.Drawing.Size(200, 40);
            this.labelMoves.TabIndex = 1;
            this.labelMoves.Text = "Ходов: 0";
            // 
            // labelMin
            // 
            this.labelMin.ForeColor = System.Drawing.Color.FromArgb(185, 195, 215);
            this.labelMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelMin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMin.Location = new System.Drawing.Point(300, 65);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(200, 40);
            this.labelMin.TabIndex = 2;
            this.labelMin.Text = "Минимум: —";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(21, 27, 41);
            this.dataGridView1.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(87, 96, 112);
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(87, 96, 112);
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ColumnHeadersVisible = false;
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(21, 27, 41);
            this.dataGridView1.Location = new System.Drawing.Point(80, 115);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView1.Size = new System.Drawing.Size(420, 420);
            this.dataGridView1.TabIndex = 3;
            // 
            // buttonRestart
            // 
            this.buttonRestart.BackColor = System.Drawing.Color.FromArgb(255, 212, 92);
            this.buttonRestart.ForeColor = System.Drawing.Color.FromArgb(21, 27, 41);
            this.buttonRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRestart.FlatAppearance.BorderSize = 0;
            this.buttonRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonRestart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.buttonRestart.Location = new System.Drawing.Point(80, 560);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(200, 55);
            this.buttonRestart.TabIndex = 4;
            this.buttonRestart.Text = "Начать заново";
            this.buttonRestart.UseVisualStyleBackColor = false;
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackColor = System.Drawing.Color.FromArgb(50, 62, 84);
            this.buttonMenu.ForeColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.buttonMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMenu.FlatAppearance.BorderSize = 0;
            this.buttonMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.buttonMenu.Location = new System.Drawing.Point(300, 560);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(200, 55);
            this.buttonMenu.TabIndex = 5;
            this.buttonMenu.Text = "В меню";
            this.buttonMenu.UseVisualStyleBackColor = false;
            // 
            // FormGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(21, 27, 41);
            this.ClientSize = new System.Drawing.Size(582, 653);
            this.Controls.Add(this.buttonMenu);
            this.Controls.Add(this.buttonRestart);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.labelMin);
            this.Controls.Add(this.labelMoves);
            this.Controls.Add(this.labelLevel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Turn off the light!";
            this.Load += new System.EventHandler(this.FormGame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelLevel;
        private System.Windows.Forms.Label labelMoves;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonRestart;
        private System.Windows.Forms.Button buttonMenu;
    }
}