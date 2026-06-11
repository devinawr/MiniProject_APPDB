
namespace MiniProject_APPDB
{
    partial class FormLaporan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLaporan));
            this.dataGridViewTopPenulis = new System.Windows.Forms.DataGridView();
            this.dataGridViewTopBuku = new System.Windows.Forms.DataGridView();
            this.dataGridViewTopKategori = new System.Windows.Forms.DataGridView();
            this.dataGridViewTopMember = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopPenulis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopBuku)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopMember)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewTopPenulis
            // 
            this.dataGridViewTopPenulis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTopPenulis.Location = new System.Drawing.Point(24, 35);
            this.dataGridViewTopPenulis.Name = "dataGridViewTopPenulis";
            this.dataGridViewTopPenulis.RowHeadersWidth = 62;
            this.dataGridViewTopPenulis.RowTemplate.Height = 28;
            this.dataGridViewTopPenulis.Size = new System.Drawing.Size(339, 294);
            this.dataGridViewTopPenulis.TabIndex = 5;
            // 
            // dataGridViewTopBuku
            // 
            this.dataGridViewTopBuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTopBuku.Location = new System.Drawing.Point(381, 35);
            this.dataGridViewTopBuku.Name = "dataGridViewTopBuku";
            this.dataGridViewTopBuku.RowHeadersWidth = 62;
            this.dataGridViewTopBuku.RowTemplate.Height = 28;
            this.dataGridViewTopBuku.Size = new System.Drawing.Size(336, 294);
            this.dataGridViewTopBuku.TabIndex = 6;
            // 
            // dataGridViewTopKategori
            // 
            this.dataGridViewTopKategori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTopKategori.Location = new System.Drawing.Point(26, 386);
            this.dataGridViewTopKategori.Name = "dataGridViewTopKategori";
            this.dataGridViewTopKategori.RowHeadersWidth = 62;
            this.dataGridViewTopKategori.RowTemplate.Height = 28;
            this.dataGridViewTopKategori.Size = new System.Drawing.Size(339, 294);
            this.dataGridViewTopKategori.TabIndex = 7;
            // 
            // dataGridViewTopMember
            // 
            this.dataGridViewTopMember.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTopMember.Location = new System.Drawing.Point(382, 386);
            this.dataGridViewTopMember.Name = "dataGridViewTopMember";
            this.dataGridViewTopMember.RowHeadersWidth = 62;
            this.dataGridViewTopMember.RowTemplate.Height = 28;
            this.dataGridViewTopMember.Size = new System.Drawing.Size(336, 294);
            this.dataGridViewTopMember.TabIndex = 8;
            // 
            // FormLaporan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(745, 740);
            this.Controls.Add(this.dataGridViewTopMember);
            this.Controls.Add(this.dataGridViewTopKategori);
            this.Controls.Add(this.dataGridViewTopBuku);
            this.Controls.Add(this.dataGridViewTopPenulis);
            this.Name = "FormLaporan";
            this.Text = "Laporan";
            this.Load += new System.EventHandler(this.FormLaporan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopPenulis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopBuku)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopMember)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridViewTopPenulis;
        private System.Windows.Forms.DataGridView dataGridViewTopBuku;
        private System.Windows.Forms.DataGridView dataGridViewTopKategori;
        private System.Windows.Forms.DataGridView dataGridViewTopMember;
    }
}