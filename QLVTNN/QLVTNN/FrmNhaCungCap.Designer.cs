namespace QLVTNN
{
    partial class FrmNhaCungCap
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
            this.btThoatNCC = new System.Windows.Forms.Button();
            this.btHuyNCC = new System.Windows.Forms.Button();
            this.btXoaNCC = new System.Windows.Forms.Button();
            this.btSuaNCC = new System.Windows.Forms.Button();
            this.btLuuNCC = new System.Windows.Forms.Button();
            this.btThemNCC = new System.Windows.Forms.Button();
            this.datagvNCC = new System.Windows.Forms.DataGridView();
            this.txtSDTNCC = new System.Windows.Forms.TextBox();
            this.txtTenNCC = new System.Windows.Forms.TextBox();
            this.txtDiaChiNCC = new System.Windows.Forms.TextBox();
            this.txtMaNCC = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btTimNCC = new System.Windows.Forms.Button();
            this.txtTimNCC = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.datagvNCC)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btThoatNCC
            // 
            this.btThoatNCC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btThoatNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThoatNCC.Location = new System.Drawing.Point(532, 9);
            this.btThoatNCC.Name = "btThoatNCC";
            this.btThoatNCC.Size = new System.Drawing.Size(83, 41);
            this.btThoatNCC.TabIndex = 31;
            this.btThoatNCC.Text = "Thoát";
            this.btThoatNCC.UseVisualStyleBackColor = false;
            this.btThoatNCC.Click += new System.EventHandler(this.btThoatKH_Click);
            // 
            // btHuyNCC
            // 
            this.btHuyNCC.BackColor = System.Drawing.Color.Tomato;
            this.btHuyNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btHuyNCC.Location = new System.Drawing.Point(418, 9);
            this.btHuyNCC.Name = "btHuyNCC";
            this.btHuyNCC.Size = new System.Drawing.Size(83, 41);
            this.btHuyNCC.TabIndex = 30;
            this.btHuyNCC.Text = "Hủy";
            this.btHuyNCC.UseVisualStyleBackColor = false;
            this.btHuyNCC.Click += new System.EventHandler(this.btHuyKH_Click);
            // 
            // btXoaNCC
            // 
            this.btXoaNCC.BackColor = System.Drawing.Color.Red;
            this.btXoaNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoaNCC.Location = new System.Drawing.Point(298, 9);
            this.btXoaNCC.Name = "btXoaNCC";
            this.btXoaNCC.Size = new System.Drawing.Size(93, 41);
            this.btXoaNCC.TabIndex = 29;
            this.btXoaNCC.Text = "Xóa";
            this.btXoaNCC.UseVisualStyleBackColor = false;
            this.btXoaNCC.Click += new System.EventHandler(this.btXoaKH_Click);
            // 
            // btSuaNCC
            // 
            this.btSuaNCC.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btSuaNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSuaNCC.Location = new System.Drawing.Point(197, 9);
            this.btSuaNCC.Name = "btSuaNCC";
            this.btSuaNCC.Size = new System.Drawing.Size(83, 41);
            this.btSuaNCC.TabIndex = 28;
            this.btSuaNCC.Text = "Sửa";
            this.btSuaNCC.UseVisualStyleBackColor = false;
            this.btSuaNCC.Click += new System.EventHandler(this.btSuaKH_Click);
            // 
            // btLuuNCC
            // 
            this.btLuuNCC.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btLuuNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLuuNCC.Location = new System.Drawing.Point(94, 9);
            this.btLuuNCC.Name = "btLuuNCC";
            this.btLuuNCC.Size = new System.Drawing.Size(88, 41);
            this.btLuuNCC.TabIndex = 27;
            this.btLuuNCC.Text = "Lưu";
            this.btLuuNCC.UseVisualStyleBackColor = false;
            this.btLuuNCC.Click += new System.EventHandler(this.btLuuKH_Click);
            // 
            // btThemNCC
            // 
            this.btThemNCC.BackColor = System.Drawing.Color.SkyBlue;
            this.btThemNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThemNCC.Location = new System.Drawing.Point(6, 9);
            this.btThemNCC.Name = "btThemNCC";
            this.btThemNCC.Size = new System.Drawing.Size(79, 41);
            this.btThemNCC.TabIndex = 26;
            this.btThemNCC.Text = "Thêm";
            this.btThemNCC.UseVisualStyleBackColor = false;
            this.btThemNCC.Click += new System.EventHandler(this.btThemKH_Click);
            // 
            // datagvNCC
            // 
            this.datagvNCC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagvNCC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.datagvNCC.Location = new System.Drawing.Point(0, 233);
            this.datagvNCC.Name = "datagvNCC";
            this.datagvNCC.Size = new System.Drawing.Size(1126, 253);
            this.datagvNCC.TabIndex = 25;
            this.datagvNCC.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagvKH_CellContentClick);
            // 
            // txtSDTNCC
            // 
            this.txtSDTNCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDTNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSDTNCC.Location = new System.Drawing.Point(739, 19);
            this.txtSDTNCC.Name = "txtSDTNCC";
            this.txtSDTNCC.Size = new System.Drawing.Size(278, 29);
            this.txtSDTNCC.TabIndex = 24;
            this.txtSDTNCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSDTNCC.TextChanged += new System.EventHandler(this.txtSDTKH_TextChanged);
            // 
            // txtTenNCC
            // 
            this.txtTenNCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNCC.Location = new System.Drawing.Point(206, 65);
            this.txtTenNCC.Name = "txtTenNCC";
            this.txtTenNCC.Size = new System.Drawing.Size(255, 29);
            this.txtTenNCC.TabIndex = 23;
            this.txtTenNCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTenNCC.TextChanged += new System.EventHandler(this.txtTenKH_TextChanged);
            // 
            // txtDiaChiNCC
            // 
            this.txtDiaChiNCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChiNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiaChiNCC.Location = new System.Drawing.Point(739, 65);
            this.txtDiaChiNCC.Name = "txtDiaChiNCC";
            this.txtDiaChiNCC.Size = new System.Drawing.Size(278, 29);
            this.txtDiaChiNCC.TabIndex = 22;
            this.txtDiaChiNCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDiaChiNCC.TextChanged += new System.EventHandler(this.txtDiaChiKH_TextChanged);
            // 
            // txtMaNCC
            // 
            this.txtMaNCC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNCC.Location = new System.Drawing.Point(206, 21);
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new System.Drawing.Size(255, 29);
            this.txtMaNCC.TabIndex = 21;
            this.txtMaNCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaNCC.TextChanged += new System.EventHandler(this.txtMaKH_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(640, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 24);
            this.label5.TabIndex = 20;
            this.label5.Text = "Địa chỉ:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(624, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 24);
            this.label4.TabIndex = 19;
            this.label4.Text = "Điện thoại:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 24);
            this.label3.TabIndex = 18;
            this.label3.Text = "Tên nhà cung cấp:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 24);
            this.label2.TabIndex = 17;
            this.label2.Text = "Mã nhà cung cấp:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1126, 40);
            this.label1.TabIndex = 16;
            this.label1.Text = "QUẢN LÝ NHÀ CUNG CẤP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtTenNCC);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtSDTNCC);
            this.groupBox1.Controls.Add(this.txtDiaChiNCC);
            this.groupBox1.Controls.Add(this.txtMaNCC);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1126, 111);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btTimNCC);
            this.groupBox2.Controls.Add(this.txtTimNCC);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.btThemNCC);
            this.groupBox2.Controls.Add(this.btLuuNCC);
            this.groupBox2.Controls.Add(this.btThoatNCC);
            this.groupBox2.Controls.Add(this.btSuaNCC);
            this.groupBox2.Controls.Add(this.btHuyNCC);
            this.groupBox2.Controls.Add(this.btXoaNCC);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(0, 151);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1126, 57);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            // 
            // btTimNCC
            // 
            this.btTimNCC.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btTimNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTimNCC.Location = new System.Drawing.Point(1017, 9);
            this.btTimNCC.Name = "btTimNCC";
            this.btTimNCC.Size = new System.Drawing.Size(71, 41);
            this.btTimNCC.TabIndex = 34;
            this.btTimNCC.Text = "Tìm";
            this.btTimNCC.UseVisualStyleBackColor = false;
            // 
            // txtTimNCC
            // 
            this.txtTimNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimNCC.Location = new System.Drawing.Point(814, 17);
            this.txtTimNCC.Name = "txtTimNCC";
            this.txtTimNCC.Size = new System.Drawing.Size(171, 26);
            this.txtTimNCC.TabIndex = 33;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(665, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(133, 20);
            this.label7.TabIndex = 32;
            this.label7.Text = "Nhập tên NCC: ";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Silver;
            this.label6.Dock = System.Windows.Forms.DockStyle.Top;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(0, 208);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1126, 25);
            this.label6.TabIndex = 34;
            this.label6.Text = "Danh sách nhà cung cấp";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmNhaCungCap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1126, 486);
            this.Controls.Add(this.datagvNCC);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmNhaCungCap";
            this.Text = "FrmNhaCungCap";
            ((System.ComponentModel.ISupportInitialize)(this.datagvNCC)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btThoatNCC;
        private System.Windows.Forms.Button btHuyNCC;
        private System.Windows.Forms.Button btXoaNCC;
        private System.Windows.Forms.Button btSuaNCC;
        private System.Windows.Forms.Button btLuuNCC;
        private System.Windows.Forms.Button btThemNCC;
        private System.Windows.Forms.DataGridView datagvNCC;
        private System.Windows.Forms.TextBox txtSDTNCC;
        private System.Windows.Forms.TextBox txtTenNCC;
        private System.Windows.Forms.TextBox txtDiaChiNCC;
        private System.Windows.Forms.TextBox txtMaNCC;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btTimNCC;
        private System.Windows.Forms.TextBox txtTimNCC;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
    }
}