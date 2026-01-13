using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp56
{
    public partial class trainingformpass : Form
    {
        public trainingformpass()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (password.Text == "" && mail.Text == "")
            {
                MessageBox.Show("Kullanıcı adı veya Şifre boş bırakılamaz", "Bilgilendirme Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (password.Text=="203908064" && mail.Text== "ibrahim.mundan1220@gop.edu.tr")
            {
                Trainingform f1 = new Trainingform();
                this.Hide();
                f1.Show();
            }            
            else
            {
                MessageBox.Show("Kullanıcı adı veya Şifre yanlış", "Bilgilendirme Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
