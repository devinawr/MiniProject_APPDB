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
    public partial class FormPinjam : Form
    {
        public FormPinjam()
        {
            InitializeComponent();
        }

        private void FormPetugas_Load(object sender, EventArgs e)
        {
        }

        private void buttonPinjam_Click(object sender, EventArgs e)
        {
            try
            {
                int idMember = int.Parse(textBoxIDMember.Text);
                int idBuku = int.Parse(textBoxIDBuku.Text);

                // Buat objek peminjaman
                Pinjam p = new Pinjam();
                p.Member = new Member { Id = idMember };
                p.BukudId = new Buku { Id = idBuku };

                int hasil = p.peminjamanLangsung();

                if (hasil > 0)
                {
                    MessageBox.Show("Peminjaman berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Peminjaman gagal! Periksa status buku atau saldo member.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("ID harus berupa angka.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
