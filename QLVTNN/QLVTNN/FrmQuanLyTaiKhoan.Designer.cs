namespace QLVTNN
{
    partial class FrmQuanLyTaiKhoan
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
            this.btTimTK = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTenNV_TK = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btThemTK = new System.Windows.Forms.Button();
            this.btSuaTK = new System.Windows.Forms.Button();
            this.btThoatTK = new System.Windows.Forms.Button();
            this.btLuuTK = new System.Windows.Forms.Button();
            this.btHuyTK = new System.Windows.Forms.Button();
            this.btXoaTK = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbbQuyen = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenTK = new System.Windows.Forms.TextBox();
            this.txtMKTK = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMaNV_TK = new System.Windows.Forms.TextBox();
            this.datagvTK = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagvTK)).BeginInit();
            this.SuspendLayout();
            // 
            // btTimTK
            // 
            this.btTimTK.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btTimTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTimTK.Location = new System.Drawing.Point(1086, 6);
            this.btTimTK.Name = "btTimTK";
            this.btTimTK.Size = new System.Drawing.Size(93, 41);
            this.btTimTK.TabIndex = 18;
            this.btTimTK.Text = "Tìm";
            this.btTimTK.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Silver;
            this.label6.Dock = System.Windows.Forms.DockStyle.Top;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(0, 227);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1214, 25);
            this.label6.TabIndex = 23;
            this.label6.Text = "Danh sách tài khoản";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btTimTK);
            this.panel1.Controls.Add(this.txtTenNV_TK);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btThemTK);
            this.panel1.Controls.Add(this.btSuaTK);
            this.panel1.Controls.Add(this.btThoatTK);
            this.panel1.Controls.Add(this.btLuuTK);
            this.panel1.Controls.Add(this.btHuyTK);
            this.panel1.Controls.Add(this.btXoaTK);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 169);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1214, 58);
            this.panel1.TabIndex = 22;
            // 
            // txtTenNV_TK
            // 
            this.txtTenNV_TK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNV_TK.Location = new System.Drawing.Point(895, 14);
            this.txtTenNV_TK.Name = "txtTenNV_TK";
            this.txtTenNV_TK.Size = new System.Drawing.Size(171, 26);
            this.txtTenNV_TK.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(720, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(169, 20);
            this.label7.TabIndex = 16;
            this.label7.Text = "Nhập tên nhân viên:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // btThemTK
            // 
            this.btThemTK.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btThemTK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btThemTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThemTK.Location = new System.Drawing.Point(19, 6);
            this.btThemTK.Name = "btThemTK";
            this.btThemTK.Size = new System.Drawing.Size(93, 41);
            this.btThemTK.TabIndex = 10;
            this.btThemTK.Text = "Thêm";
            this.btThemTK.UseVisualStyleBackColor = false;
            this.btThemTK.Click += new System.EventHandler(this.btThemTK_Click_1);
            // 
            // btSuaTK
            // 
            this.btSuaTK.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btSuaTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSuaTK.Location = new System.Drawing.Point(248, 6);
            this.btSuaTK.Name = "btSuaTK";
            this.btSuaTK.Size = new System.Drawing.Size(93, 41);
            this.btSuaTK.TabIndex = 12;
            this.btSuaTK.Text = "Sửa";
            this.btSuaTK.UseVisualStyleBackColor = false;
            // 
            // btThoatTK
            // 
            this.btThoatTK.BackColor = System.Drawing.Color.Red;
            this.btThoatTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThoatTK.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btThoatTK.Location = new System.Drawing.Point(599, 6);
            this.btThoatTK.Name = "btThoatTK";
            this.btThoatTK.Size = new System.Drawing.Size(93, 41);
            this.btThoatTK.TabIndex = 15;
            this.btThoatTK.Text = "Thoát";
            this.btThoatTK.UseVisualStyleBackColor = false;
            // 
            // btLuuTK
            // 
            this.btLuuTK.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btLuuTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLuuTK.Location = new System.Drawing.Point(133, 6);
            this.btLuuTK.Name = "btLuuTK";
            this.btLuuTK.Size = new System.Drawing.Size(93, 41);
            this.btLuuTK.TabIndex = 11;
            this.btLuuTK.Text = "Lưu";
            this.btLuuTK.UseVisualStyleBackColor = false;
            // 
            // btHuyTK
            // 
            this.btHuyTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btHuyTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btHuyTK.Location = new System.Drawing.Point(485, 6);
            this.btHuyTK.Name = "btHuyTK";
            this.btHuyTK.Size = new System.Drawing.Size(93, 41);
            this.btHuyTK.TabIndex = 14;
            this.btHuyTK.Text = "Hủy";
            this.btHuyTK.UseVisualStyleBackColor = false;
            // 
            // btXoaTK
            // 
            this.btXoaTK.BackColor = System.Drawing.Color.Salmon;
            this.btXoaTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoaTK.Location = new System.Drawing.Point(367, 6);
            this.btXoaTK.Name = "btXoaTK";
            this.btXoaTK.Size = new System.Drawing.Size(93, 41);
            this.btXoaTK.TabIndex = 13;
            this.btXoaTK.Text = "Xóa";
            this.btXoaTK.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Controls.Add(this.cbbQuyen);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtTenTK);
            this.groupBox1.Controls.Add(this.txtMKTK);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtMaNV_TK);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1214, 129);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin chung";
            // 
            // cbbQuyen
            // 
            this.cbbQuyen.FormattingEnabled = true;
            this.cbbQuyen.Location = new System.Drawing.Point(784, 76);
            this.cbbQuyen.Name = "cbbQuyen";
            this.cbbQuyen.Size = new System.Drawing.Size(173, 33);
            this.cbbQuyen.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tên tài khoản:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mật khẩu:";
            // 
            // txtTenTK
            // 
            this.txtTenTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenTK.Location = new System.Drawing.Point(177, 41);
            this.txtTenTK.Name = "txtTenTK";
            this.txtTenTK.Size = new System.Drawing.Size(236, 29);
            this.txtTenTK.TabIndex = 7;
            this.txtTenTK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMKTK
            // 
            this.txtMKTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMKTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMKTK.Location = new System.Drawing.Point(177, 87);
            this.txtMKTK.Name = "txtMKTK";
            this.txtMKTK.Size = new System.Drawing.Size(236, 29);
            this.txtMKTK.TabIndex = 5;
            this.txtMKTK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(634, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mã nhân viên:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(676, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "Quyền:";
            // 
            // txtMaNV_TK
            // 
            this.txtMaNV_TK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaNV_TK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNV_TK.Location = new System.Drawing.Point(784, 36);
            this.txtMaNV_TK.Name = "txtMaNV_TK";
            this.txtMaNV_TK.Size = new System.Drawing.Size(208, 29);
            this.txtMaNV_TK.TabIndex = 8;
            this.txtMaNV_TK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // datagvTK
            // 
            this.datagvTK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagvTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datagvTK.GridColor = System.Drawing.Color.White;
            this.datagvTK.Location = new System.Drawing.Point(0, 252);
            this.datagvTK.Name = "datagvTK";
            this.datagvTK.RowHeadersWidth = 51;
            this.datagvTK.Size = new System.Drawing.Size(1214, 198);
            this.datagvTK.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1214, 40);
            this.label1.TabIndex = 19;
            this.label1.Text = "QUẢN LÝ TÀI KHOẢN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmQuanLyTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 450);
            this.Controls.Add(this.datagvTK);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmQuanLyTaiKhoan";
            this.Text = "FrmQuanLyTaiKhoan";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagvTK)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btTimTK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtTenNV_TK;
        private System.Windows.Forms.Button btThemTK;
        private System.Windows.Forms.Button btSuaTK;
        private System.Windows.Forms.Button btThoatTK;
        private System.Windows.Forms.Button btLuuTK;
        private System.Windows.Forms.Button btHuyTK;
        private System.Windows.Forms.Button btXoaTK;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTenTK;
        private System.Windows.Forms.TextBox txtMKTK;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaNV_TK;
        private System.Windows.Forms.DataGridView datagvTK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbbQuyen;
    }
}