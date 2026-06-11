
namespace MiniProject_APPDB
{
    partial class FormAmbilBooking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAmbilBooking));
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonPinjam = new System.Windows.Forms.Button();
            this.textBoxIdBooking = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(148, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(305, 26);
            this.label2.TabIndex = 12;
            this.label2.Text = "Pengambilan Buku Booking";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MistyRose;
            this.panel1.Controls.Add(this.buttonPinjam);
            this.panel1.Controls.Add(this.textBoxIdBooking);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(38, 79);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(514, 158);
            this.panel1.TabIndex = 13;
            // 
            // buttonPinjam
            // 
            this.buttonPinjam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPinjam.Location = new System.Drawing.Point(350, 99);
            this.buttonPinjam.Name = "buttonPinjam";
            this.buttonPinjam.Size = new System.Drawing.Size(121, 38);
            this.buttonPinjam.TabIndex = 4;
            this.buttonPinjam.Text = "Pinjam";
            this.buttonPinjam.UseVisualStyleBackColor = true;
            this.buttonPinjam.Click += new System.EventHandler(this.buttonPinjam_Click);
            // 
            // textBoxIdBooking
            // 
            this.textBoxIdBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxIdBooking.Location = new System.Drawing.Point(167, 38);
            this.textBoxIdBooking.Name = "textBoxIdBooking";
            this.textBoxIdBooking.Size = new System.Drawing.Size(304, 30);
            this.textBoxIdBooking.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "ID Booking";
            // 
            // FormAmbilBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(589, 267);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Name = "FormAmbilBooking";
            this.Text = "Ambil Booking";
            this.Load += new System.EventHandler(this.FormAmbilBooking_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button buttonPinjam;
        private System.Windows.Forms.TextBox textBoxIdBooking;
        private System.Windows.Forms.Label label3;
    }
}