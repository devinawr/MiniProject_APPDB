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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {

        }

        private void labelSignUp_Click(object sender, EventArgs e)
        {
            FormRegister form = new FormRegister();
            form.Show();
            this.Hide();
        }

        private void buttonSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                string nama = textBoxNama.Text.Trim();
                string nohp = textBoxNoHp.Text.Trim();

                if (string.IsNullOrEmpty(nama) || string.IsNullOrEmpty(nohp))
                {
                    throw new Exception("Nama dan No Handphone tidak boleh kosong.");
                }

                Member m = new Member();
                bool loginSukses = m.CheckLogin(nama, nohp);

                if (loginSukses)
                {
                    MessageBox.Show("Login berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormMenu formMenu = new FormMenu();
                    this.Hide();
                    formMenu.ShowDialog();
                }
                else
                {
                    throw new Exception("Nama atau No Handphone salah.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
