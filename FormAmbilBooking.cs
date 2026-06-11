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
    public partial class FormAmbilBooking : Form
    {
        public FormAmbilBooking()
        {
            InitializeComponent();
        }

        private void FormAmbilBooking_Load(object sender, EventArgs e)
        {

        }

        private void buttonPinjam_Click(object sender, EventArgs e)
        {
            int idBooking = int.Parse(textBoxIdBooking.Text);

            Booking booking = new Booking();
            booking.Id = idBooking;

            try
            {
                int result = booking.ambilBukuBooking();
                if (result > 0)
                {
                    MessageBox.Show("Buku berhasil dipinjam!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Gagal meminjam buku. Pastikan ID Booking valid.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
