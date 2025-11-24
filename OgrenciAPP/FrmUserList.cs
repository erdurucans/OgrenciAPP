using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OgrenciAPP
{
    public partial class FrmUserList : Form
    {
        public FrmUserList()
        {
            InitializeComponent();
        }

        private void FrmUserList_Load(object sender, EventArgs e)
        {
            Listele();
           
        }

        private void Listele()
        {
            VTislemleri vt = new VTislemleri();
            dataGridView1.DataSource = vt.Listele();
            
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            
            FrmKullaniciEkle frmEkle = new FrmKullaniciEkle();

            frmEkle.MdiParent = Application.OpenForms["MainForm"];
            frmEkle.Show();
           
        }
    }
}
