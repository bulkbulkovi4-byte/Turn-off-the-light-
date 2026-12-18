namespace TurnOffTheLight_SELF_DEV
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.LevelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemLevel1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemLevel2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemLevel3 = new System.Windows.Forms.ToolStripMenuItem();
            this.RulesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelLevel = new System.Windows.Forms.Label();
            this.labelRecord = new System.Windows.Forms.Label();
            this.buttonPlay = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(233)))), ((int)(((byte)(241)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LevelsToolStripMenuItem,
            this.RulesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(582, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // LevelsToolStripMenuItem
            // 
            this.LevelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemLevel1,
            this.toolStripMenuItemLevel2,
            this.toolStripMenuItemLevel3});
            this.LevelsToolStripMenuItem.Name = "LevelsToolStripMenuItem";
            this.LevelsToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            this.LevelsToolStripMenuItem.Text = "Уровни";
            // 
            // toolStripMenuItemLevel1
            // 
            this.toolStripMenuItemLevel1.Checked = true;
            this.toolStripMenuItemLevel1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.toolStripMenuItemLevel1.Name = "toolStripMenuItemLevel1";
            this.toolStripMenuItemLevel1.Size = new System.Drawing.Size(204, 26);
            this.toolStripMenuItemLevel1.Text = "Уровень 1 (3×3)";
            this.toolStripMenuItemLevel1.Click += new System.EventHandler(this.toolStripMenuItemLevel1_Click);
            // 
            // toolStripMenuItemLevel2
            // 
            this.toolStripMenuItemLevel2.Name = "toolStripMenuItemLevel2";
            this.toolStripMenuItemLevel2.Size = new System.Drawing.Size(204, 26);
            this.toolStripMenuItemLevel2.Text = "Уровень 2 (4×4)";
            this.toolStripMenuItemLevel2.Click += new System.EventHandler(this.toolStripMenuItemLevel2_Click);
            // 
            // toolStripMenuItemLevel3
            // 
            this.toolStripMenuItemLevel3.Name = "toolStripMenuItemLevel3";
            this.toolStripMenuItemLevel3.Size = new System.Drawing.Size(204, 26);
            this.toolStripMenuItemLevel3.Text = "Уровень 3 (5×5)";
            this.toolStripMenuItemLevel3.Click += new System.EventHandler(this.toolStripMenuItemLevel3_Click);
            // 
            // RulesToolStripMenuItem
            // 
            this.RulesToolStripMenuItem.Name = "RulesToolStripMenuItem";
            this.RulesToolStripMenuItem.Size = new System.Drawing.Size(84, 24);
            this.RulesToolStripMenuItem.Text = "Правила";
            this.RulesToolStripMenuItem.Click += new System.EventHandler(this.RulesToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(212)))), ((int)(((byte)(92)))));
            this.labelTitle.Location = new System.Drawing.Point(0, 150);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(582, 90);
            this.labelTitle.TabIndex = 2;
            this.labelTitle.Text = "Turn off the light!";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelLevel
            // 
            this.labelLevel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLevel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.labelLevel.Location = new System.Drawing.Point(0, 282);
            this.labelLevel.Name = "labelLevel";
            this.labelLevel.Size = new System.Drawing.Size(582, 48);
            this.labelLevel.TabIndex = 3;
            this.labelLevel.Text = "Уровень 1";
            this.labelLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRecord
            // 
            this.labelRecord.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRecord.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(195)))), ((int)(((byte)(215)))));
            this.labelRecord.Location = new System.Drawing.Point(0, 332);
            this.labelRecord.Name = "labelRecord";
            this.labelRecord.Size = new System.Drawing.Size(582, 38);
            this.labelRecord.TabIndex = 4;
            this.labelRecord.Text = "Рекорд: —";
            this.labelRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonPlay
            // 
            this.buttonPlay.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.buttonPlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(212)))), ((int)(((byte)(92)))));
            this.buttonPlay.FlatAppearance.BorderSize = 0;
            this.buttonPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPlay.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.buttonPlay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(27)))), ((int)(((byte)(41)))));
            this.buttonPlay.Location = new System.Drawing.Point(181, 427);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(220, 66);
            this.buttonPlay.TabIndex = 5;
            this.buttonPlay.Text = "Играть";
            this.buttonPlay.UseVisualStyleBackColor = false;
            this.buttonPlay.Click += new System.EventHandler(this.buttonPlay_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(27)))), ((int)(((byte)(41)))));
            this.ClientSize = new System.Drawing.Size(582, 653);
            this.Controls.Add(this.buttonPlay);
            this.Controls.Add(this.labelRecord);
            this.Controls.Add(this.labelLevel);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Turn off the light!";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem LevelsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemLevel1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemLevel2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemLevel3;
        private System.Windows.Forms.ToolStripMenuItem RulesToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelLevel;
        private System.Windows.Forms.Label labelRecord;
        private System.Windows.Forms.Button buttonPlay;
    }
}

