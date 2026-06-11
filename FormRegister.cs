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
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {

        }

        private void FormRegister_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                // Ambil input dari form
                string nama = textBoxNama.Text.Trim();
                string alamat = textBoxAlamat.Text.Trim();
                string email = textBoxEmail.Text.Trim();
                string nohp = textBoxNoHp.Text.Trim();
                int deposit = Convert.ToInt32(textBoxDeposit.Text);

                if (deposit < 1000)
                {
                    throw new Exception("Deposit Minimal harus 1000");
                }

                // Buat objek Member dan panggil TambahMember
                Member m = new Member();
                int hasil = m.TambahMember(nama, alamat, email, nohp, deposit);
               

                // Cek hasil
                if (hasil > 0)
                {
                    MessageBox.Show("Member berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormMenu formMenu = new FormMenu();
                    this.Hide();
                    formMenu.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Gagal menambahkan member.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Bersihkan input
                textBoxNama.Clear();
                textBoxAlamat.Clear();
                textBoxEmail.Clear();
                textBoxNoHp.Clear();
                textBoxDeposit.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Pastikan deposit diisi dengan angka yang valid.", "Input Salah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
