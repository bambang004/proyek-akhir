using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyek_Akhir_Kel_2
{
    public partial class Fokus : Form
    {
        int totalDetik = 15 * 60; // 15 menit = 900 detik
        int sisaDetik = 15 * 60;
        bool sedangBerjalan = false;
        // Variabel untuk menandai apakah timer sudah habis
        bool timerHabis = false;

        public Fokus()
        {
            InitializeComponent(); 

            lblWaktu.Parent = pictureBox1;
            lblWaktu.BackColor = Color.Transparent;

            // Pusatkan label di tengah PictureBox (tadi kurang tutup kurung di sini)
            lblWaktu.Location = new Point(
                (pictureBox1.Width - lblWaktu.Width) / 2,
                (pictureBox1.Height - lblWaktu.Height) / 2
            );

            // Inisialisasi teks jam pada Label
            timerHabis = true;

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard("");
            dashboard.Show();
            this.Hide();
        }

        private void btnCatatan_Click(object sender, EventArgs e)
        {
            LihatCatatan lihatCatatan = new LihatCatatan();
            lihatCatatan.Show();
            this.Hide();
        }

        private void btnHariini_Click(object sender, EventArgs e)
        {
            Today today = new Today();
            today.Show();
            this.Hide();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timerFokus.Stop();
            sedangBerjalan = false;
            sisaDetik = totalDetik;

            lblWaktu.Text = "15:00";
            btnMulai.Text = "▶ Mulai";
            lblStatus.Text = "Siap Mulai";
            lblStatus.ForeColor = Color.White;

            pictureBox1.Invalidate(); // Kosongkan kembali lingkarannya
        }

        private void TampilkanWaktu()
        {
            int menit = sisaDetik / 60;
            int detik = sisaDetik % 60;

            lblWaktu.Text = menit.ToString("00") + ":" + detik.ToString("00");
        }

        private void btnMulai_Click(object sender, EventArgs e)
        {
            if (!sedangBerjalan)
            {
                timerFokus.Start();
                sedangBerjalan = true;
                btnMulai.Text = "⏸ Jeda";
                lblStatus.Text = "Sedang Fokus...";
                lblStatus.ForeColor = Color.FromArgb(56, 189, 248); // Biru menyala
            }
            else
            {
                timerFokus.Stop();
                sedangBerjalan = false;
                btnMulai.Text = "▶ Mulai";
                lblStatus.Text = "Dijeda";
                lblStatus.ForeColor = Color.Orange;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            {
                Graphics g = pictureBox1.CreateGraphics();
                g.SmoothingMode = SmoothingMode.AntiAlias; // Biar garis lingkaran halus tidak bergerigi
                

                int ketebalan = 12;
                int padding = 10;
                Rectangle rect = new Rectangle(
                    padding,
                    padding,
                    pictureBox1.Width - (padding * 2),
                    pictureBox1.Height - (padding * 2)
                );

                // A. Gambar Lingkaran Latar Belakang (Track redup)
                using (Pen penTrack = new Pen(Color.FromArgb(45, 55, 75), ketebalan))
                {
                    g.DrawArc(penTrack, rect, 0, 360);
                }

                // B. Hitung sudut lingkaran berdasarkan waktu yang sudah berjalan
                float progress = (float)(totalDetik - sisaDetik) / totalDetik;
                float sweepAngle = 360f * progress;

                // C. Gambar Lingkaran Progress yang "Menyala"
                if (sweepAngle > 0)
                {
                    using (Pen penMenyala = new Pen(Color.FromArgb(56, 189, 248), ketebalan))
                    {
                        penMenyala.StartCap = LineCap.Round;
                        penMenyala.EndCap = LineCap.Round;

                        // Mulai dari jam 12 (-90 derajat)
                        g.DrawArc(penMenyala, rect, -90, sweepAngle);
                    }
                }
            }}

        private void timerFokus_Tick(object sender, EventArgs e)
        {

            if (sisaDetik > 0)
            {
                sisaDetik--;


                // Update teks jam pada Label
                TimeSpan waktu = TimeSpan.FromSeconds(sisaDetik);
                lblWaktu.Text = $"{waktu.Minutes:D2}:{waktu.Seconds:D2}";

                // Memaksa PictureBox menggambar ulang lingkaran (menambah panjang garis)
                pictureBox1.Invalidate();
            }
            else
            {
                // Saat waktu habis (00:00) dan bulatan penuh 360 derajat
                timerFokus.Stop();
                sedangBerjalan = false;
                btnMulai.Text = "▶ Mulai";
                lblStatus.Text = "Sesi Selesai!";
                lblStatus.ForeColor = Color.LightGreen;

                pictureBox1.Invalidate(); // Pastikan lingkaran penuh 100%
                MessageBox.Show("Waktu fokus selesai!", "Pomodoro", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string isiSingkat =richTextBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(isiSingkat) || isiSingkat == "Tulis catatan atau point Penting saat fokus")
            {
                MessageBox.Show("Silakan tulis catatan singkat terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simpan ke penampung data bersama dengan judul otomatis "Catatan Singkat Sesi Fokus"
            DataCatatan.DaftarCatatan.Add(new ItemCatatan
            {
                Judul = "Catatan Singkat Sesi Fokus",
                Isi = isiSingkat
            });

            // Tampilkan notifikasi berhasil disimpan
            MessageBox.Show("Catatan berhasil disimpan!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Kosongkan kembali kotak input
            richTextBox1.Clear();

            // Tandai bahwa target fokus telah selesai
            if (timerHabis)
            {
                DataCatatan.TargetFokusSelesai = true;
            }
        }
    } }
