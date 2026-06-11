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
    public partial class FormPengembalian : Form
    {
        public FormPengembalian()
        {
            InitializeComponent();
        }

        private void FormPengembalian_Load(object sender, EventArgs e)
        {

        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                int idPinjam = int.Parse(textBoxIdPinjam.Text.Trim());
                DateTime tglKembali = dateTimePickerTglKembali.Value;
                string kondisi = comboBoxKondisiBuku.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(kondisi))
                {
                    MessageBox.Show("Silakan pilih kondisi buku.");
                    return;
                }
                Pinjam p = new Pinjam
                {
                    Id = idPinjam,
                    Tglkembalireal = tglKembali,
                    Kondisibuku = kondisi
                };

                int hasil = p.pengembalianBuku();

                if (hasil > 0)
                {
                    MessageBox.Show("Pengembalian berhasil.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Pengembalian gagal.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
