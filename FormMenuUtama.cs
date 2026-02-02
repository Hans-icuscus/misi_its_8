using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static AplToko.GlobalVariable;

namespace AplToko
{
    public partial class FormMenuUtama : Form
    {
        public FormMenuUtama()
        {
            InitializeComponent();
        }
        private void loadprofilpic()
        {
            try
            {
                string imageUrl = "https://picsum.photos/200";

                profilePic.SizeMode = PictureBoxSizeMode.StretchImage;
                profilePic.LoadAsync(imageUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat foto profil: " + ex.Message);
            }
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {
            lblHalo.Text = $"Halo, {LoggedInUsername}!\nApa yang ingin Anda lakukan hari ini?";

            waktuLogin.Text = "Waktu Login: " + DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm");

            loadprofilpic();
        }

        private void btnProduk_Click(object sender, EventArgs e)
        {
            FormProdukUtama form = new FormProdukUtama();
            form.ShowDialog();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            FormTransaksiPenjualan form = new FormTransaksiPenjualan();
            form.ShowDialog();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan form = new FormLaporan();
            form.ShowDialog();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();

                Login formLogin = new Login();
                formLogin.ShowDialog();

                this.Close();
            }

        }

        private void profilePic_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, profilePic.Width - 1, profilePic.Height - 1);
            profilePic.Region = new Region(gp);
        }
    }
}
