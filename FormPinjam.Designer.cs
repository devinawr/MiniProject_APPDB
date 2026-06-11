
namespace MiniProject_APPDB
{
    partial class FormPinjam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPinjam));
            this.label2 = new System.Windows.Forms.Label();
            this.buttonPinjam = new System.Windows.Forms.Button();
            this.textBoxIDMember = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxIDBuku = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(206, 26);
            this.label2.TabIndex = 2;
            this.label2.Text = "Peminjaman Buku";
            // 
            // buttonPinjam
            // 
            this.buttonPinjam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPinjam.Location = new System.Drawing.Point(350, 154);
            this.buttonPinjam.Name = "buttonPinjam";
            this.buttonPinjam.Size = new System.Drawing.Size(121, 38);
            this.buttonPinjam.TabIndex = 4;
            this.buttonPinjam.Text = "Pinjam";
            this.buttonPinjam.UseVisualStyleBackColor = true;
            this.buttonPinjam.Click += new System.EventHandler(this.buttonPinjam_Click);
            // 
            // textBoxIDMember
            // 
            this.textBoxIDMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxIDMember.Location = new System.Drawing.Point(209, 38);
            this.textBoxIDMember.Name = "textBoxIDMember";
            this.textBoxIDMember.Size = new System.Drawing.Size(262, 30);
            this.textBoxIDMember.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "ID Buku";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(32, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "ID Member";
            // 
            // textBoxIDBuku
            // 
            this.textBoxIDBuku.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxIDBuku.Location = new System.Drawing.Point(209, 92);
            this.textBoxIDBuku.Name = "textBoxIDBuku";
            this.textBoxIDBuku.Size = new System.Drawing.Size(262, 30);
            this.textBoxIDBuku.TabIndex = 8;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MistyRose;
            this.panel1.Controls.Add(this.buttonPinjam);
            this.panel1.Controls.Add(this.textBoxIDMember);
            this.panel1.Controls.Add(this.textBoxIDBuku);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(32, 82);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(521, 233);
            this.panel1.TabIndex = 9;
            // 
            // FormPinjam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(200)))), ((int)(((byte)(203)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(595, 354);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Name = "FormPinjam";
            this.Text = "Petugas";
            this.Load += new System.EventHandler(this.FormPetugas_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonPinjam;
        private System.Windows.Forms.TextBox textBoxIDMember;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxIDBuku;
        private System.Windows.Forms.Panel panel1;
    }
}