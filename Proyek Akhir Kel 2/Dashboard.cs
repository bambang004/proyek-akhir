using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyek_Akhir_Kel_2
{
    public partial class Dashboard : Form
    {
        
        public Dashboard(string namaUser)
        {
            InitializeComponent();
            UpdateProgressTarget();
            lblname.Text = "Halo, " + namaUser + "!";
            label4.Text = "Semangat mengejar impianmu hari ini " + namaUser;

        }


        // Method untuk memperbarui progress bar dan label target
        private void UpdateProgressTarget()
        {
            int selesai = DataCatatan.HitungTargetSelesai();

            // Ganti 'progressBar1' dan 'lblTarget' sesuai (Name) di desain FormDashboard punyamu
            progressBar1.Maximum = 3;
            progressBar1.Value = selesai;
            lblTarget.Text = $"{selesai} / 3 Target";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void btnCatatan_Click(object sender, EventArgs e)
        {
            LihatCatatan form = new LihatCatatan();
            form.Show();
            this.Hide();
        }

        private void btnBelajar_Click(object sender, EventArgs e)
        {
            Fokus form = new Fokus();
            form.Show();
            this.Hide();
        }

        private void btnHariini_Click(object sender, EventArgs e)
        {
            Today form = new Today();
            form.Show();
            this.Hide();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnFokus_Click(object sender, EventArgs e)
        {
            Fokus form = new Fokus();
            form.Show();
            this.Hide();
        }
    }
}
