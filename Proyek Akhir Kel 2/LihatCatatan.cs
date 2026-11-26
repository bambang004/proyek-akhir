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
    public partial class LihatCatatan : Form
    {
        public LihatCatatan()
        {
            InitializeComponent();
        }

        private void btnHariini_Click(object sender, EventArgs e)
        {
            Today form = new Today();
            form.Show();
            this.Hide();
        }

        private void btnFokus_Click(object sender, EventArgs e)
        {
            Fokus form = new Fokus();
            form.Show();
            this.Hide();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            txtJudulCatatan.Clear();
            rtxtIsiCatatan.Clear();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {

            {
                // Simpan catatan ke daftar penyimpanan
                DataCatatan.TargetCatatanSelesai = true;

                // Ambil judul dan isi catatan dari TextBox dan RichTextBox
                string judul = txtJudulCatatan.Text.Trim();
                string isi = rtxtIsiCatatan.Text.Trim();

                if (string.IsNullOrWhiteSpace(judul) || judul == "Masukan Judul Catatan..." ||
                    string.IsNullOrWhiteSpace(isi) || isi == "Tuliskan isi catatan kamu...")
                {
                    MessageBox.Show("Silakan isi judul dan isi catatan terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. Kotak Utama Catatan Baru (langsung diatur ukuran & warnanya, tidak perlu referensi panel lain)
                Panel pnlBaru = new Panel();
                pnlBaru.Size = new Size(580, 112); // Sesuaikan lebar (760) jika kotakmu lebih lebar/sempit
                pnlBaru.BackColor = Color.FromArgb(24, 30, 54);
                pnlBaru.BorderStyle = BorderStyle.FixedSingle;
                pnlBaru.Margin = new Padding(0, 0, 0, 12);

                // 2. Label Judul Catatan Baru
                Label lblJudulBaru = new Label();
                lblJudulBaru.Text = judul;
                lblJudulBaru.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lblJudulBaru.ForeColor = Color.White;
                lblJudulBaru.AutoSize = true;
                lblJudulBaru.Location = new Point(18, 16);

                // 3. Label Isi Catatan Baru
                Label lblIsiBaru = new Label();
                lblIsiBaru.Text = isi;
                lblIsiBaru.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                lblIsiBaru.ForeColor = Color.LightGray;
                lblIsiBaru.MaximumSize = new Size(pnlBaru.Width - 90, 0);
                lblIsiBaru.AutoSize = true;
                lblIsiBaru.Location = new Point(18, 48);
                
                // 4. Tombol Sampah Baru (langsung muncul ikon tong sampah & pas di dalam kotak 580x112)
                Button btnHapusBaru = new Button();
                btnHapusBaru.Size = new Size(38, 38);
                btnHapusBaru.Location = new Point(525, 37); // X=525 (di kanan dalam kotak 580), Y=37 (tengah vertikal)
                btnHapusBaru.FlatStyle = FlatStyle.Flat;
                btnHapusBaru.FlatAppearance.BorderSize = 0;
                btnHapusBaru.BackColor = Color.Transparent;
                btnHapusBaru.ForeColor = Color.LightGray;
                btnHapusBaru.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular);
                btnHapusBaru.Text = "🗑";
                btnHapusBaru.Cursor = Cursors.Hand;
                
                btnHapusBaru.Click += (s, ev) => pnlBaru.Dispose();

                pnlBaru.Controls.Add(lblJudulBaru);
                pnlBaru.Controls.Add(lblIsiBaru);
                pnlBaru.Controls.Add(btnHapusBaru);

                // Ganti 'flowLayoutPanel1' di bawah ini dengan (Name) FlowLayoutPanel di desain LihatCatatan.cs punyamu
                flowPanelCatatan.Controls.Add(pnlBaru);

                txtJudulCatatan.Clear();
                rtxtIsiCatatan.Clear();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Dashboard form = new Dashboard("");
            form.Show();
            this.Hide();
        }

        private void btnHapusCatatan_Click(object sender, EventArgs e)
        {
            panelCatatan.Visible = false;
        }

        private void btnHapusCatatan2_Click(object sender, EventArgs e)
        {
            panelCatatan.Visible = false;
        }

        private void btnBelajar_Click(object sender, EventArgs e)
        {
            Fokus form = new Fokus();
            form.Show(); this.Hide();
        }


        // Method untuk menambahkan kartu catatan ke FlowLayoutPanel
        private void TambahKartuCatatan(ItemCatatan item)
        {
            Panel pnlBaru = new Panel();
            pnlBaru.Size = new Size(580, 112); // Sesuaikan lebar dengan flowPanelCatatan punyamu
            pnlBaru.BackColor = Color.FromArgb(24, 30, 54);
            pnlBaru.BorderStyle = BorderStyle.FixedSingle;
            pnlBaru.Margin = new Padding(0, 0, 0, 12);

            Label lblJudulBaru = new Label();
            lblJudulBaru.Text = item.Judul;
            lblJudulBaru.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblJudulBaru.ForeColor = Color.White;
            lblJudulBaru.AutoSize = true;
            lblJudulBaru.Location = new Point(18, 16);

            Label lblIsiBaru = new Label();
            lblIsiBaru.Text = item.Isi;
            lblIsiBaru.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblIsiBaru.ForeColor = Color.LightGray;
            lblIsiBaru.MaximumSize = new Size(pnlBaru.Width - 90, 0);
            lblIsiBaru.AutoSize = true;
            lblIsiBaru.Location = new Point(18, 48);

            Button btnHapusBaru = new Button();
            btnHapusBaru.Size = new Size(38, 38);
            btnHapusBaru.Location = new Point(525, 37);
            btnHapusBaru.FlatStyle = FlatStyle.Flat;
            btnHapusBaru.FlatAppearance.BorderSize = 0;
            btnHapusBaru.BackColor = Color.Transparent;
            btnHapusBaru.ForeColor = Color.LightGray;
            btnHapusBaru.Font = new Font("Segoe UI Emoji", 13F, FontStyle.Regular);
            btnHapusBaru.Text = "🗑";
            btnHapusBaru.Cursor = Cursors.Hand;

            btnHapusBaru.Click += (s, ev) =>
            {
                DataCatatan.DaftarCatatan.Remove(item); // Hapus juga dari daftar penyimpanan
                pnlBaru.Dispose();
            };

            pnlBaru.Controls.Add(lblJudulBaru);
            pnlBaru.Controls.Add(lblIsiBaru);
            pnlBaru.Controls.Add(btnHapusBaru);

            flowPanelCatatan.Controls.Add(pnlBaru);
        }


        // Event handler untuk Load Form
        private void LihatCatatan_Load(object sender, EventArgs e)
        {
            foreach (var catatan in DataCatatan.DaftarCatatan)
            {
                TambahKartuCatatan(catatan);
            }
        }
    }
}
