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
    public partial class FormTopUp : Form
    {
        public FormTopUp()
        {
            InitializeComponent();
        }

        private void buttonTopup_Click(object sender, EventArgs e)
        {
            try
            {
                int idMember = Convert.ToInt32(textBoxIdMember.Text.Trim());
                int jumlah = Convert.ToInt32(textBoxJumlah.Text.Trim());

                if (idMember <= 0)
                    throw new Exception("ID Member tidak valid.");
                if (jumlah <= 0)
                    throw new Exception("Jumlah top up harus lebih dari 0.");

                Member member = new Member();
                member.Id = idMember;

                Topup topUp = new Topup();
                topUp.Member = member;
                topUp.Jumlah = jumlah;

                int hasil = topUp.topUpDeposit();

                if (hasil > 0)
                {
                    MessageBox.Show("Top up berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxJumlah.Clear();
                    textBoxIdMember.Clear();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Top up gagal.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Masukkan ID dan jumlah dalam bentuk angka.", "Format Salah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormTopUp_Load(object sender, EventArgs e)
        {

        }
    }
}
