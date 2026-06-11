using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniProject_APPDB
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void topUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormTopUp"];
            FormTopUp form = new FormTopUp();
            form.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormBooking"];
            FormBooking form = new FormBooking();
            form.Show();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormBuku"];
            FormBuku form = new FormBuku();
            form.Show();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }

        private void pengembalianBukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormPengembalian"];
            FormPengembalian form = new FormPengembalian();
            form.Show();
        }

        private void pinjamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormPinjam"];
            FormPinjam form = new FormPinjam();
            form.Show();
        }

        private void laporanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormLaporan"];
            FormLaporan form = new FormLaporan();
            form.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ambilBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = Application.OpenForms["FormAmbilBooking"];
            FormAmbilBooking form = new FormAmbilBooking();
            form.Show();
        }
    }
}
