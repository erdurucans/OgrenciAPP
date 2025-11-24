using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OgrenciAPP
{
    public partial class FrmKullaniciEkle : Form
    {
        public FrmKullaniciEkle()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            VTislemleri vt = new VTislemleri();
            // string pass = vt.MD5Sifrele(txtPassword.Text);
            string pass = vt.SHA256Sifrele(txtPassword.Text);
            string gender = "";
            if (rdErkek.Checked)
            {
                gender = "Erkek";
            } else if (rdKadin.Checked)
            {
                gender = "Kadın";
            }

            vt.Ekle(txtFullName.Text, txtUserName.Text, pass,chk_isAktif.Checked, gender);
        }
    }
}
