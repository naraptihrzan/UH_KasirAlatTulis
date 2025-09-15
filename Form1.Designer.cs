namespace UH_AlatTulis
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            comboBarangPensil = new ComboBox();
            label2 = new Label();
            txtNama = new TextBox();
            txtTotal = new TextBox();
            txtBayar = new TextBox();
            txtKembali = new TextBox();
            btnClear = new Button();
            numJumlahPensil = new NumericUpDown();
            btnProses = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtHargaPensil = new TextBox();
            comboBarangPulpen = new ComboBox();
            comboBarangBuktul = new ComboBox();
            comboBarangPenggaris = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            numJumlahPulpen = new NumericUpDown();
            numJumlahBuktul = new NumericUpDown();
            numJumlahPenggaris = new NumericUpDown();
            txtHargaPulpen = new TextBox();
            txtHargaBuktul = new TextBox();
            txtHargaPenggaris = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numJumlahPensil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahPulpen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBuktul).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahPenggaris).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 26);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Nama Kasir";
            // 
            // comboBarangPensil
            // 
            comboBarangPensil.FormattingEnabled = true;
            comboBarangPensil.Items.AddRange(new object[] { "Faber Castle", "Joyko", "Kenko" });
            comboBarangPensil.Location = new Point(57, 148);
            comboBarangPensil.Name = "comboBarangPensil";
            comboBarangPensil.Size = new Size(151, 28);
            comboBarangPensil.TabIndex = 2;
            comboBarangPensil.SelectedIndexChanged += comboBarang_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 125);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 3;
            label2.Text = "Pensil";
            label2.Click += label2_Click;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(57, 62);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(326, 27);
            txtNama.TabIndex = 4;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(557, 63);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(125, 27);
            txtTotal.TabIndex = 5;
            txtTotal.TextChanged += textBox2_TextChanged;
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(557, 111);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(125, 27);
            txtBayar.TabIndex = 6;
            txtBayar.TextChanged += textBox3_TextChanged;
            // 
            // txtKembali
            // 
            txtKembali.Location = new Point(557, 164);
            txtKembali.Name = "txtKembali";
            txtKembali.Size = new Size(125, 27);
            txtKembali.TabIndex = 7;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(588, 222);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 8;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // numJumlahPensil
            // 
            numJumlahPensil.Location = new Point(214, 148);
            numJumlahPensil.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPensil.Name = "numJumlahPensil";
            numJumlahPensil.Size = new Size(38, 27);
            numJumlahPensil.TabIndex = 9;
            numJumlahPensil.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPensil.ValueChanged += numJumlah_ValueChanged;
            // 
            // btnProses
            // 
            btnProses.Location = new Point(478, 222);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(94, 29);
            btnProses.TabIndex = 10;
            btnProses.Text = "Proses";
            btnProses.UseVisualStyleBackColor = true;
            btnProses.Click += btnProses_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(478, 70);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 12;
            label3.Text = "Total";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(478, 118);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 13;
            label4.Text = "Bayar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(478, 171);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 14;
            label5.Text = "Kembali";
            // 
            // txtHargaPensil
            // 
            txtHargaPensil.Location = new Point(258, 148);
            txtHargaPensil.Name = "txtHargaPensil";
            txtHargaPensil.Size = new Size(125, 27);
            txtHargaPensil.TabIndex = 15;
            // 
            // comboBarangPulpen
            // 
            comboBarangPulpen.AutoCompleteCustomSource.AddRange(new string[] { "Faber Castle", "Joyko", "Zebra", "Standart" });
            comboBarangPulpen.FormattingEnabled = true;
            comboBarangPulpen.Items.AddRange(new object[] { "Faber Castel", "Standart", "Zebra" });
            comboBarangPulpen.Location = new Point(57, 216);
            comboBarangPulpen.Name = "comboBarangPulpen";
            comboBarangPulpen.Size = new Size(151, 28);
            comboBarangPulpen.TabIndex = 17;
            comboBarangPulpen.SelectedIndexChanged += comboBarangPulpen_SelectedIndexChanged;
            // 
            // comboBarangBuktul
            // 
            comboBarangBuktul.AutoCompleteCustomSource.AddRange(new string[] { "BigBoss", "SiDU", "Kiky" });
            comboBarangBuktul.FormattingEnabled = true;
            comboBarangBuktul.Items.AddRange(new object[] { "SiDU", "BigBoss", "Kiky" });
            comboBarangBuktul.Location = new Point(57, 283);
            comboBarangBuktul.Name = "comboBarangBuktul";
            comboBarangBuktul.Size = new Size(151, 28);
            comboBarangBuktul.TabIndex = 18;
            comboBarangBuktul.SelectedIndexChanged += comboBarangBuktul_SelectedIndexChanged;
            // 
            // comboBarangPenggaris
            // 
            comboBarangPenggaris.FormattingEnabled = true;
            comboBarangPenggaris.Items.AddRange(new object[] { "Butterfly", "Joyko", "Kenko" });
            comboBarangPenggaris.Location = new Point(57, 352);
            comboBarangPenggaris.Name = "comboBarangPenggaris";
            comboBarangPenggaris.Size = new Size(151, 28);
            comboBarangPenggaris.TabIndex = 19;
            comboBarangPenggaris.SelectedIndexChanged += comboBarangPenggaris_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(40, 193);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 20;
            label7.Text = "Pulpen";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(40, 260);
            label8.Name = "label8";
            label8.Size = new Size(75, 20);
            label8.TabIndex = 21;
            label8.Text = "Buku Tulis";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(40, 329);
            label9.Name = "label9";
            label9.Size = new Size(73, 20);
            label9.TabIndex = 22;
            label9.Text = "Penggaris";
            // 
            // numJumlahPulpen
            // 
            numJumlahPulpen.Location = new Point(214, 218);
            numJumlahPulpen.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPulpen.Name = "numJumlahPulpen";
            numJumlahPulpen.Size = new Size(38, 27);
            numJumlahPulpen.TabIndex = 23;
            numJumlahPulpen.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPulpen.ValueChanged += numJumlahPulpen_ValueChanged;
            // 
            // numJumlahBuktul
            // 
            numJumlahBuktul.Location = new Point(214, 284);
            numJumlahBuktul.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahBuktul.Name = "numJumlahBuktul";
            numJumlahBuktul.Size = new Size(38, 27);
            numJumlahBuktul.TabIndex = 24;
            numJumlahBuktul.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahBuktul.ValueChanged += numJumlahBuktul_ValueChanged;
            // 
            // numJumlahPenggaris
            // 
            numJumlahPenggaris.Location = new Point(214, 353);
            numJumlahPenggaris.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPenggaris.Name = "numJumlahPenggaris";
            numJumlahPenggaris.Size = new Size(38, 27);
            numJumlahPenggaris.TabIndex = 25;
            numJumlahPenggaris.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numJumlahPenggaris.ValueChanged += numJumlahPenggaris_ValueChanged;
            // 
            // txtHargaPulpen
            // 
            txtHargaPulpen.Location = new Point(258, 224);
            txtHargaPulpen.Name = "txtHargaPulpen";
            txtHargaPulpen.Size = new Size(125, 27);
            txtHargaPulpen.TabIndex = 26;
            // 
            // txtHargaBuktul
            // 
            txtHargaBuktul.Location = new Point(258, 284);
            txtHargaBuktul.Name = "txtHargaBuktul";
            txtHargaBuktul.Size = new Size(125, 27);
            txtHargaBuktul.TabIndex = 27;
            // 
            // txtHargaPenggaris
            // 
            txtHargaPenggaris.Location = new Point(258, 352);
            txtHargaPenggaris.Name = "txtHargaPenggaris";
            txtHargaPenggaris.Size = new Size(125, 27);
            txtHargaPenggaris.TabIndex = 28;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2025_09_15_at_15_18_37_399c90fc_removebg_preview;
            pictureBox1.Location = new Point(578, 184);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(178, 307);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(740, 421);
            Controls.Add(txtHargaPenggaris);
            Controls.Add(txtHargaBuktul);
            Controls.Add(txtHargaPulpen);
            Controls.Add(numJumlahPenggaris);
            Controls.Add(numJumlahBuktul);
            Controls.Add(numJumlahPulpen);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(comboBarangPenggaris);
            Controls.Add(comboBarangBuktul);
            Controls.Add(comboBarangPulpen);
            Controls.Add(txtHargaPensil);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnProses);
            Controls.Add(numJumlahPensil);
            Controls.Add(btnClear);
            Controls.Add(txtKembali);
            Controls.Add(txtBayar);
            Controls.Add(txtTotal);
            Controls.Add(txtNama);
            Controls.Add(label2);
            Controls.Add(comboBarangPensil);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numJumlahPensil).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahPulpen).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBuktul).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahPenggaris).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBarangPensil;
        private Label label2;
        private TextBox txtNama;
        private TextBox txtTotal;
        private TextBox txtBayar;
        private TextBox txtKembali;
        private Button btnClear;
        private NumericUpDown numJumlahPensil;
        private Button btnProses;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtHargaPensil;
        private ComboBox comboBarangPulpen;
        private ComboBox comboBarangBuktul;
        private ComboBox comboBarangPenggaris;
        private Label label7;
        private Label label8;
        private Label label9;
        private NumericUpDown numJumlahPulpen;
        private NumericUpDown numJumlahBuktul;
        private NumericUpDown numJumlahPenggaris;
        private TextBox txtHargaPulpen;
        private TextBox txtHargaBuktul;
        private TextBox txtHargaPenggaris;
        private PictureBox pictureBox1;
    }
}
