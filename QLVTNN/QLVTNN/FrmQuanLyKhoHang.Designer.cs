namespace QLVTNN
{
    partial class FrmQuanLyKhoHang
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btThemTK = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btxemall = new System.Windows.Forms.Button();
            this.datagvKhoHang = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagvKhoHang)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1228, 43);
            this.label1.TabIndex = 20;
            this.label1.Text = "QUẢN LÝ KHO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(220, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 24);
            this.label3.TabIndex = 21;
            this.label3.Text = "Mã sản phẩm: ";
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(435, 32);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(186, 32);
            this.comboBox1.TabIndex = 22;
            // 
            // btThemTK
            // 
            this.btThemTK.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btThemTK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btThemTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThemTK.Location = new System.Drawing.Point(669, 25);
            this.btThemTK.Name = "btThemTK";
            this.btThemTK.Size = new System.Drawing.Size(93, 41);
            this.btThemTK.TabIndex = 23;
            this.btThemTK.Text = "Xem";
            this.btThemTK.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btxemall);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btThemTK);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1228, 100);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            // 
            // btxemall
            // 
            this.btxemall.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btxemall.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btxemall.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btxemall.ForeColor = System.Drawing.Color.Black;
            this.btxemall.Location = new System.Drawing.Point(803, 25);
            this.btxemall.Name = "btxemall";
            this.btxemall.Size = new System.Drawing.Size(112, 41);
            this.btxemall.TabIndex = 24;
            this.btxemall.Text = "Xem tất cả";
            this.btxemall.UseVisualStyleBackColor = false;
            this.btxemall.Click += new System.EventHandler(this.btxemall_Click);
            // 
            // datagvKhoHang
            // 
            this.datagvKhoHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagvKhoHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datagvKhoHang.Location = new System.Drawing.Point(0, 166);
            this.datagvKhoHang.Name = "datagvKhoHang";
            this.datagvKhoHang.RowHeadersWidth = 51;
            this.datagvKhoHang.Size = new System.Drawing.Size(1228, 284);
            this.datagvKhoHang.TabIndex = 25;
            this.datagvKhoHang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagvKhoHang_CellContentClick);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1228, 23);
            this.label2.TabIndex = 26;
            this.label2.Text = "Thông tin chi tiết";
            // 
            // FrmQuanLyKhoHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 450);
            this.Controls.Add(this.datagvKhoHang);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmQuanLyKhoHang";
            this.Text = "FrmQuanLyKhoHang";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagvKhoHang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btThemTK;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView datagvKhoHang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btxemall;
    }
}