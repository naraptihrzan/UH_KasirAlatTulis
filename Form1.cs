namespace UH_AlatTulis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void Total()
        {
            int total, HargaPensil = 0, HargaPulpen = 0, HargaBuktul = 0, HargaPenggaris = 0;
            int.TryParse(txtHargaPensil.Text, out HargaPensil);
            int.TryParse(txtHargaPulpen.Text, out HargaPulpen);
            int.TryParse(txtHargaBuktul.Text, out HargaBuktul);
            int.TryParse(txtHargaPenggaris.Text, out HargaPenggaris);


            int jumlahPensil = (int)numJumlahPensil.Value;
            int jumlahPulpen = (int)numJumlahPulpen.Value;
            int jumlahBuktul = (int)numJumlahBuktul.Value;
            int jumlahPenggaris = (int)numJumlahPenggaris.Value;

            total = (HargaPensil * jumlahPensil) + (HargaPulpen * jumlahPulpen) + (HargaBuktul * jumlahBuktul) + (HargaPenggaris * jumlahPenggaris);
            txtTotal.Text = Convert.ToString(total);
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (txtBayar.Text == "" || txtBayar.Text == "")
            {
                txtBayar.Text = "";
            }
            else
            {
                int a = Convert.ToInt32(txtBayar.Text);
                int b = Convert.ToInt32(txtTotal.Text);
                int kembali = 0;
                kembali = a - b;

                txtKembali.Text = kembali.ToString();
            }
        }

        private void comboBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;

            pilih = comboBarangPensil.SelectedIndex;
            switch (pilih)
            {
                case 0:
                    txtHargaPensil.Text = "5000";
                    break;
                case 1:
                    txtHargaPensil.Text = "4000";
                    break;
                case 2:
                    txtHargaPensil.Text = "3000";
                    break;
            }
            Total();
        }

        private void numJumlah_ValueChanged(object sender, EventArgs e)
        {
            Total();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHargaPensil.Clear();
            txtNama.Clear();
            txtTotal.Clear();
            txtBayar.Clear();
            txtKembali.Clear();
            comboBarangPensil.Text = string.Empty;
            numJumlahPensil.Value = 1;
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            {
                {
                    int total = Convert.ToInt32(txtTotal.Text == "" ? "0" : txtTotal.Text);

                    double ppn = total * 0.1;
                    double totalAkhir = total + ppn;

                    string tanggal = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                    // Hitung kembaliannya berdasarkan Total Akhir
                    double bayar = Convert.ToDouble(txtBayar.Text == "" ? "0" : txtBayar.Text);
                    double kembali = bayar - totalAkhir;

                    // Siapkan isi daftar barang
                    string daftarBarang = "";

                    if (!string.IsNullOrEmpty(comboBarangPensil.Text) && numJumlahPensil.Value > 0)
                    {
                        daftarBarang += "Pensil (" + comboBarangPensil.Text + ") x " + numJumlahPensil.Value +
                                        " = Rp." + (Convert.ToInt32(txtHargaPensil.Text == "" ? "0" : txtHargaPensil.Text) * numJumlahPensil.Value) + "\n";
                    }

                    if (!string.IsNullOrEmpty(comboBarangPulpen.Text) && numJumlahPulpen.Value > 0)
                    {
                        daftarBarang += "Pulpen (" + comboBarangPulpen.Text + ") x " + numJumlahPulpen.Value +
                                        " = Rp." + (Convert.ToInt32(txtHargaPulpen.Text == "" ? "0" : txtHargaPulpen.Text) * numJumlahPulpen.Value) + "\n";
                    }

                    if (!string.IsNullOrEmpty(comboBarangBuktul.Text) && numJumlahBuktul.Value > 0)
                    {
                        daftarBarang += "Buku Tulis (" + comboBarangBuktul.Text + ") x " + numJumlahBuktul.Value +
                                        " = Rp." + (Convert.ToInt32(txtHargaBuktul.Text == "" ? "0" : txtHargaBuktul.Text) * numJumlahBuktul.Value) + "\n";
                    }

                    if (!string.IsNullOrEmpty(comboBarangPenggaris.Text) && numJumlahPenggaris.Value > 0)
                    {
                        daftarBarang += "Penggaris (" + comboBarangPenggaris.Text + ") x " + numJumlahPenggaris.Value +
                                        " = Rp." + (Convert.ToInt32(txtHargaPenggaris.Text == "" ? "0" : txtHargaPenggaris.Text) * numJumlahPenggaris.Value) + "\n";
                    }

                    // Buat struk nota
                    string nota = "===== STRUK PEMBAYARAN =====\n" +
                                  "Tanggal    : " + tanggal + "\n" +
                                  "Kasir      : " + txtNama.Text + "\n\n" +
                                  "Daftar Belanja:\n" + daftarBarang + "\n" +
                                  "Total      : Rp." + total + "\n" +
                                  "PPN (10%)  : Rp." + ppn + "\n" +
                                  "Total Akhir: Rp." + totalAkhir + "\n" +
                                  "Bayar      : Rp." + bayar + "\n" +
                                  "Kembali    : Rp." + kembali + "\n" +
                                  "==============================";

                    MessageBox.Show(nota, "Nota Struk", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Update ke textbox juga biar sinkron
                    txtKembali.Text = kembali.ToString();
                }

            }

        }

        private void comboBarangPulpen_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;

            pilih = comboBarangPulpen.SelectedIndex;
            switch (pilih)
            {
                case 0:
                    txtHargaPulpen.Text = "8000";
                    break;
                case 1:
                    txtHargaPulpen.Text = "4000";
                    break;
                case 2:
                    txtHargaPulpen.Text = "6000";
                    break;
            }
            Total();
        }

        private void comboBarangBuktul_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;

            pilih = comboBarangBuktul.SelectedIndex;
            switch (pilih)
            {
                case 0:
                    txtHargaBuktul.Text = "15000";
                    break;
                case 1:
                    txtHargaBuktul.Text = "14000";
                    break;
                case 2:
                    txtHargaBuktul.Text = "12000";
                    break;
            }
            Total();
        }

        private void comboBarangPenggaris_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih;

            pilih = comboBarangPenggaris.SelectedIndex;
            switch (pilih)
            {
                case 0:
                    txtHargaPenggaris.Text = "8000";
                    break;
                case 1:
                    txtHargaPenggaris.Text = "6000";
                    break;
                case 2:
                    txtHargaPenggaris.Text = "7000";
                    break;
            }
            Total();
        }

        private void numJumlahPulpen_ValueChanged(object sender, EventArgs e)
        {
            Total();
        }

        private void numJumlahBuktul_ValueChanged(object sender, EventArgs e)
        {
            Total();
        }

        private void numJumlahPenggaris_ValueChanged(object sender, EventArgs e)
        {
            Total();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

