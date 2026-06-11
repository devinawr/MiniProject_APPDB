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
    public partial class FormBuku : Form
    {
        public FormBuku()
        {
            InitializeComponent();
        }

        private void FormBuku_Load(object sender, EventArgs e)
        {
            Buku buku = new Buku();
            List<Buku> bukuList = new List<Buku>();
            bukuList = buku.GetDataBuku();
            dataGridViewBuku.DataSource = bukuList;

        }
    }
}
