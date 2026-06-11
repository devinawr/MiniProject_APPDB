
namespace MiniProject_APPDB
{
    partial class FormPengembalian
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPengembalian));
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxIdPinjam = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxKondisiBuku = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePickerTglKembali = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MistyRose;
            this.panel1.Controls.Add(this.buttonSimpan);
            this.panel1.Controls.Add(this.textBoxIdPinjam);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.comboBoxKondisiBuku);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimePickerTglKembali);
            this.panel1.Location = new System.Drawing.Point(86, 92);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(729, 271);
            this.panel1.TabIndex = 3;
            // 
            // textBoxIdPinjam
            // 
            this.textBoxIdPinjam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxIdPinjam.Location = new System.Drawing.Point(337, 40);
            this.textBoxIdPinjam.Multiline = true;
            this.textBoxIdPinjam.Name = "textBoxIdPinjam";
            this.textBoxIdPinjam.Size = new System.Drawing.Size(354, 34);
            this.textBoxIdPinjam.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "ID Pinjam";
            // 
            // comboBoxKondisiBuku
            // 
            this.comboBoxKondisiBuku.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxKondisiBuku.FormattingEnabled = true;
            this.comboBoxKondisiBuku.Items.AddRange(new object[] {
            "Rusak",
            "Tidak Rusak"});
            this.comboBoxKondisiBuku.Location = new System.Drawing.Point(337, 160);
            this.comboBoxKondisiBuku.Name = "comboBoxKondisiBuku";
            this.comboBoxKondisiBuku.Size = new System.Drawing.Size(354, 33);
            this.comboBoxKondisiBuku.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(139, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "Kondisi Buku";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(29, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(234, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Tanggal Pengembalian";
            // 
            // dateTimePickerTglKembali
            // 
            this.dateTimePickerTglKembali.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerTglKembali.Location = new System.Drawing.Point(337, 98);
            this.dateTimePickerTglKembali.Name = "dateTimePickerTglKembali";
            this.dateTimePickerTglKembali.Size = new System.Drawing.Size(354, 30);
            this.dateTimePickerTglKembali.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(336, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(246, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "Pengembalian Buku";
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.Location = new System.Drawing.Point(591, 218);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(100, 37);
            this.buttonSimpan.TabIndex = 12;
            this.buttonSimpan.Text = "Simpan";
            this.buttonSimpan.UseVisualStyleBackColor = true;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // FormPengembalian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(902, 386);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Name = "FormPengembalian";
            this.Text = "Pengembalian Buku";
            this.Load += new System.EventHandler(this.FormPengembalian_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxKondisiBuku;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePickerTglKembali;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxIdPinjam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonSimpan;
    }
}