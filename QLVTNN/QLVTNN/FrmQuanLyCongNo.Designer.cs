namespace QLVTNN
{
    partial class FrmQuanLyCongNo
    {
        ///  
        /// Required designer variable.
        
        private System.ComponentModel.IContainer components = null;

        ///  
        /// Clean up any resources being used.
        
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

        ///  
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.côngNợKháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.côngNợNhàCungCấpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlCongNo = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.côngNợKháchHàngToolStripMenuItem,
            this.côngNợNhàCungCấpToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(800, 29);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // côngNợKháchHàngToolStripMenuItem
            // 
            this.côngNợKháchHàngToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.côngNợKháchHàngToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.côngNợKháchHàngToolStripMenuItem.Name = "côngNợKháchHàngToolStripMenuItem";
            this.côngNợKháchHàngToolStripMenuItem.Size = new System.Drawing.Size(179, 25);
            this.côngNợKháchHàngToolStripMenuItem.Text = "Công nợ khách hàng";
            this.côngNợKháchHàngToolStripMenuItem.Click += new System.EventHandler(this.côngNợKháchHàngToolStripMenuItem_Click);
            // 
            // côngNợNhàCungCấpToolStripMenuItem
            // 
            this.côngNợNhàCungCấpToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.côngNợNhàCungCấpToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.côngNợNhàCungCấpToolStripMenuItem.Name = "côngNợNhàCungCấpToolStripMenuItem";
            this.côngNợNhàCungCấpToolStripMenuItem.Size = new System.Drawing.Size(192, 25);
            this.côngNợNhàCungCấpToolStripMenuItem.Text = "Công nợ nhà cung cấp";
            this.côngNợNhàCungCấpToolStripMenuItem.Click += new System.EventHandler(this.côngNợNhàCungCấpToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thoátToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(66, 25);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // pnlCongNo
            // 
            this.pnlCongNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCongNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlCongNo.Location = new System.Drawing.Point(0, 29);
            this.pnlCongNo.Name = "pnlCongNo";
            this.pnlCongNo.Size = new System.Drawing.Size(800, 421);
            this.pnlCongNo.TabIndex = 1;
            this.pnlCongNo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCongNo_Paint);
            // 
            // FrmQuanLyCongNo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlCongNo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmQuanLyCongNo";
            this.Text = "FrmQuanLyCongNo";
            this.Load += new System.EventHandler(this.FrmQuanLyCongNo_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem côngNợKháchHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem côngNợNhàCungCấpToolStripMenuItem;
        private System.Windows.Forms.Panel pnlCongNo;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
    }
}