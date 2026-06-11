using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;

namespace MiniProject_APPDB
{
    public partial class FormLaporan : Form
    {
        public FormLaporan()
        {
            InitializeComponent();
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            try
            {
                // PENULIS
                Penulis penulis = new Penulis();
                List<Penulis> topPenulis = penulis.getTopPenulis();
                dataGridViewTopPenulis.DataSource = topPenulis;

                // BUKU
                Buku buku = new Buku();
                List<Buku> topBuku = buku.getTopBuku();
                dataGridViewTopBuku.DataSource = topBuku;

                // KATEGORI
                Kategori kategori = new Kategori();
                List<Kategori> topKategori = kategori.getTopKategori();
                dataGridViewTopKategori.DataSource = topKategori;

                // MEMBER
                Member member = new Member();
                List<Member> topMember = member.getTopMember();
                dataGridViewTopMember.DataSource = topMember;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
