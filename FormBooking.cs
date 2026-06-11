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
    public partial class FormBooking : Form
    {
        public FormBooking()
        {
            InitializeComponent();
        }

        private void FormBooking_Load(object sender, EventArgs e)
        {

        }

        private void buttonBooking_Click(object sender, EventArgs e)
        {
            try
            {
                int idMember = int.Parse(textBoxIDMember.Text);
                int idBuku = int.Parse(textBoxIDBuku.Text);

                Booking b = new Booking();
                b.Member = new Member { Id = idMember };
                b.BukuId = new Buku { Id = idBuku };

                int hasil = b.bookingBuku();

                if (hasil > 0)
                {
                    MessageBox.Show("Booking berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Booking gagal! Periksa status buku", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
