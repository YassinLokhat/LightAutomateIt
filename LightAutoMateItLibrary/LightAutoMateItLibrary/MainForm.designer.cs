namespace LightAutoMateItLibrary
{
    partial class MainForm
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
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
         this.tbLog = new System.Windows.Forms.TextBox();
         this.menuStrip1 = new System.Windows.Forms.MenuStrip();
         this.startStopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.resetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.mouseToolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.statusStrip1 = new System.Windows.Forms.StatusStrip();
         this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
         this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
         this.menuStrip1.SuspendLayout();
         this.statusStrip1.SuspendLayout();
         this.SuspendLayout();
         // 
         // tbLog
         // 
         this.tbLog.BackColor = System.Drawing.Color.Black;
         this.tbLog.Dock = System.Windows.Forms.DockStyle.Fill;
         this.tbLog.Font = new System.Drawing.Font("Courier New", 10F);
         this.tbLog.ForeColor = System.Drawing.Color.Lime;
         this.tbLog.Location = new System.Drawing.Point(0, 24);
         this.tbLog.Multiline = true;
         this.tbLog.Name = "tbLog";
         this.tbLog.ReadOnly = true;
         this.tbLog.Size = new System.Drawing.Size(800, 404);
         this.tbLog.TabIndex = 0;
         // 
         // menuStrip1
         // 
         this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.startStopToolStripMenuItem,
            this.resetToolStripMenuItem,
            this.mouseToolToolStripMenuItem});
         this.menuStrip1.Location = new System.Drawing.Point(0, 0);
         this.menuStrip1.Name = "menuStrip1";
         this.menuStrip1.Size = new System.Drawing.Size(800, 24);
         this.menuStrip1.TabIndex = 1;
         this.menuStrip1.Text = "menuStrip1";
         // 
         // startStopToolStripMenuItem
         // 
         this.startStopToolStripMenuItem.Name = "startStopToolStripMenuItem";
         this.startStopToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
         this.startStopToolStripMenuItem.Text = "Start";
         this.startStopToolStripMenuItem.Click += new System.EventHandler(this._startStopToolStripMenuItem_Click);
         // 
         // resetToolStripMenuItem
         // 
         this.resetToolStripMenuItem.Name = "resetToolStripMenuItem";
         this.resetToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
         this.resetToolStripMenuItem.Text = "Reset";
         this.resetToolStripMenuItem.Click += new System.EventHandler(this._resetToolStripMenuItem_Click);
         // 
         // mouseToolToolStripMenuItem
         // 
         this.mouseToolToolStripMenuItem.Name = "mouseToolToolStripMenuItem";
         this.mouseToolToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
         this.mouseToolToolStripMenuItem.Text = "Mouse Tool";
         this.mouseToolToolStripMenuItem.Click += new System.EventHandler(this._mouseToolToolStripMenuItem_Click);
         // 
         // statusStrip1
         // 
         this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
         this.statusStrip1.Location = new System.Drawing.Point(0, 428);
         this.statusStrip1.Name = "statusStrip1";
         this.statusStrip1.Size = new System.Drawing.Size(800, 22);
         this.statusStrip1.TabIndex = 2;
         this.statusStrip1.Text = "statusStrip1";
         // 
         // toolStripStatusLabel1
         // 
         this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
         this.toolStripStatusLabel1.Size = new System.Drawing.Size(61, 17);
         this.toolStripStatusLabel1.Text = "Shortcut : ";
         // 
         // toolStripStatusLabel2
         // 
         this.toolStripStatusLabel2.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
         this.toolStripStatusLabel2.Size = new System.Drawing.Size(105, 17);
         this.toolStripStatusLabel2.Text = "Ctrl + Alt + S";
         // 
         // MainForm
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(800, 450);
         this.Controls.Add(this.tbLog);
         this.Controls.Add(this.statusStrip1);
         this.Controls.Add(this.menuStrip1);
         this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
         this.MainMenuStrip = this.menuStrip1;
         this.Name = "MainForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
         this.Text = "Light AutoMateIt 2.0 - {AUTOMATE_NAME} Log";
         this.menuStrip1.ResumeLayout(false);
         this.menuStrip1.PerformLayout();
         this.statusStrip1.ResumeLayout(false);
         this.statusStrip1.PerformLayout();
         this.ResumeLayout(false);
         this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbLog;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem startStopToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mouseToolToolStripMenuItem;
      private System.Windows.Forms.StatusStrip statusStrip1;
      private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
      private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
   }
}

