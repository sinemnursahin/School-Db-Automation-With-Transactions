namespace SinavOgrenciEF
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpOgrenci = new System.Windows.Forms.GroupBox();
            this.lblID = new System.Windows.Forms.Label();
            this.txtOgrenciID = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblFoto = new System.Windows.Forms.Label();
            this.txtFoto = new System.Windows.Forms.TextBox();
            this.lblKulup = new System.Windows.Forms.Label();
            this.cmbKulup = new System.Windows.Forms.ComboBox();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTransactionOgrenciEkle = new System.Windows.Forms.Button();
            this.btnTransactionFotoGuncelle = new System.Windows.Forms.Button();
            this.grpNotlar = new System.Windows.Forms.GroupBox();
            this.lblDers = new System.Windows.Forms.Label();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.lblSinav1 = new System.Windows.Forms.Label();
            this.txtSinav1 = new System.Windows.Forms.TextBox();
            this.lblSinav2 = new System.Windows.Forms.Label();
            this.txtSinav2 = new System.Windows.Forms.TextBox();
            this.lblSinav3 = new System.Windows.Forms.Label();
            this.txtSinav3 = new System.Windows.Forms.TextBox();
            this.btnSpNotEkle = new System.Windows.Forms.Button();
            this.btnSpDersBasari = new System.Windows.Forms.Button();
            this.grpSorgular = new System.Windows.Forms.GroupBox();
            this.btnAdaArtan = new System.Windows.Forms.Button();
            this.btnSoyadAzalan = new System.Windows.Forms.Button();
            this.btnIlk3 = new System.Windows.Forms.Button();
            this.btnABaslayan = new System.Windows.Forms.Button();
            this.btnNBiten = new System.Windows.Forms.Button();
            this.btnOrtUstu = new System.Windows.Forms.Button();
            this.btnDurumListe = new System.Windows.Forms.Button();
            this.btnGecenKalan = new System.Windows.Forms.Button();
            this.btnSpOgrenciDetay = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAraAd = new System.Windows.Forms.TextBox();
            this.btnSinav1Toplam = new System.Windows.Forms.Button();
            this.btnSinav1Ortalama = new System.Windows.Forms.Button();
            this.btnEnYuksekOrt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grpOgrenci.SuspendLayout();
            this.grpNotlar.SuspendLayout();
            this.grpSorgular.SuspendLayout();
            this.SuspendLayout();

            // 
            // grpOgrenci
            // 
            this.grpOgrenci.Controls.Add(this.lblID);
            this.grpOgrenci.Controls.Add(this.txtOgrenciID);
            this.grpOgrenci.Controls.Add(this.lblAd);
            this.grpOgrenci.Controls.Add(this.txtAd);
            this.grpOgrenci.Controls.Add(this.lblSoyad);
            this.grpOgrenci.Controls.Add(this.txtSoyad);
            this.grpOgrenci.Controls.Add(this.lblFoto);
            this.grpOgrenci.Controls.Add(this.txtFoto);
            this.grpOgrenci.Controls.Add(this.lblKulup);
            this.grpOgrenci.Controls.Add(this.cmbKulup);
            this.grpOgrenci.Controls.Add(this.btnListele);
            this.grpOgrenci.Controls.Add(this.btnEkle);
            this.grpOgrenci.Controls.Add(this.btnSil);
            this.grpOgrenci.Controls.Add(this.btnGuncelle);
            this.grpOgrenci.Controls.Add(this.btnTransactionOgrenciEkle);
            this.grpOgrenci.Controls.Add(this.btnTransactionFotoGuncelle);
            this.grpOgrenci.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.grpOgrenci.Location = new System.Drawing.Point(12, 270);
            this.grpOgrenci.Name = "grpOgrenci";
            this.grpOgrenci.Size = new System.Drawing.Size(320, 278);
            this.grpOgrenci.TabIndex = 0;
            this.grpOgrenci.TabStop = false;
            this.grpOgrenci.Text = "Öğrenci Kayıt İşlemleri";

            // Konumlandırmalar (SOL PANEL)
            this.lblID.Text = "ID:"; this.lblID.Location = new System.Drawing.Point(15, 30); this.lblID.AutoSize = true;
            this.txtOgrenciID.Location = new System.Drawing.Point(80, 27); this.txtOgrenciID.Size = new System.Drawing.Size(110, 21); this.txtOgrenciID.Enabled = false;

            this.lblAd.Text = "AD:"; this.lblAd.Location = new System.Drawing.Point(15, 60); this.lblAd.AutoSize = true;
            this.txtAd.Location = new System.Drawing.Point(80, 57); this.txtAd.Size = new System.Drawing.Size(110, 21);

            this.lblSoyad.Text = "SOYAD:"; this.lblSoyad.Location = new System.Drawing.Point(15, 90); this.lblSoyad.AutoSize = true;
            this.txtSoyad.Location = new System.Drawing.Point(80, 87); this.txtSoyad.Size = new System.Drawing.Size(110, 21);

            this.lblFoto.Text = "FOTO:"; this.lblFoto.Location = new System.Drawing.Point(15, 120); this.lblFoto.AutoSize = true;
            this.txtFoto.Location = new System.Drawing.Point(80, 117); this.txtFoto.Size = new System.Drawing.Size(110, 21);

            this.lblKulup.Text = "KULÜP:"; this.lblKulup.Location = new System.Drawing.Point(15, 150); this.lblKulup.AutoSize = true;
            this.cmbKulup.Location = new System.Drawing.Point(80, 147); this.cmbKulup.Size = new System.Drawing.Size(110, 23);

            // Butonlar (SOL PANEL)
            this.btnListele.Text = "LİSTELE"; this.btnListele.Location = new System.Drawing.Point(210, 27); this.btnListele.Size = new System.Drawing.Size(100, 30);
            this.btnEkle.Text = "EKLE"; this.btnEkle.Location = new System.Drawing.Point(210, 63); this.btnEkle.Size = new System.Drawing.Size(100, 30);
            this.btnSil.Text = "SİL"; this.btnSil.Location = new System.Drawing.Point(210, 99); this.btnSil.Size = new System.Drawing.Size(100, 30);
            this.btnGuncelle.Text = "GÜNCELLE"; this.btnGuncelle.Location = new System.Drawing.Point(210, 135); this.btnGuncelle.Size = new System.Drawing.Size(100, 30);

            this.btnTransactionOgrenciEkle.Text = "Trans. Ekle"; this.btnTransactionOgrenciEkle.Location = new System.Drawing.Point(18, 190); this.btnTransactionOgrenciEkle.Size = new System.Drawing.Size(130, 35);
            this.btnTransactionFotoGuncelle.Text = "Trans. Foto"; this.btnTransactionFotoGuncelle.Location = new System.Drawing.Point(170, 190); this.btnTransactionFotoGuncelle.Size = new System.Drawing.Size(130, 35);

            // 
            // grpNotlar (ORTA PANEL - DÜZELTİLDİ)
            // 
            this.grpNotlar.Controls.Add(this.lblDers); this.grpNotlar.Controls.Add(this.cmbDers);
            this.grpNotlar.Controls.Add(this.lblSinav1); this.grpNotlar.Controls.Add(this.txtSinav1);
            this.grpNotlar.Controls.Add(this.lblSinav2); this.grpNotlar.Controls.Add(this.txtSinav2);
            this.grpNotlar.Controls.Add(this.lblSinav3); this.grpNotlar.Controls.Add(this.txtSinav3);
            this.grpNotlar.Controls.Add(this.btnSpNotEkle); this.grpNotlar.Controls.Add(this.btnSpDersBasari);
            this.grpNotlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.grpNotlar.Location = new System.Drawing.Point(340, 270);
            this.grpNotlar.Name = "grpNotlar";
            this.grpNotlar.Size = new System.Drawing.Size(250, 278);
            this.grpNotlar.TabIndex = 1;
            this.grpNotlar.TabStop = false;
            this.grpNotlar.Text = "Sınav Notları";

            // Etiketler ve Kutular Arası Mesafeyi Açtım (Gri sorunu çözümü)
            this.lblDers.Text = "DERS:"; this.lblDers.Location = new System.Drawing.Point(20, 35); this.lblDers.AutoSize = true;
            this.cmbDers.Location = new System.Drawing.Point(90, 32); this.cmbDers.Size = new System.Drawing.Size(140, 23);

            this.lblSinav1.Text = "SNV 1:"; this.lblSinav1.Location = new System.Drawing.Point(20, 75); this.lblSinav1.AutoSize = true;
            this.txtSinav1.Location = new System.Drawing.Point(90, 72); this.txtSinav1.Size = new System.Drawing.Size(60, 21);

            this.lblSinav2.Text = "SNV 2:"; this.lblSinav2.Location = new System.Drawing.Point(20, 115); this.lblSinav2.AutoSize = true;
            this.txtSinav2.Location = new System.Drawing.Point(90, 112); this.txtSinav2.Size = new System.Drawing.Size(60, 21);

            this.lblSinav3.Text = "SNV 3:"; this.lblSinav3.Location = new System.Drawing.Point(20, 155); this.lblSinav3.AutoSize = true;
            this.txtSinav3.Location = new System.Drawing.Point(90, 152); this.txtSinav3.Size = new System.Drawing.Size(60, 21);

            this.btnSpNotEkle.Text = "NOT EKLE (SP)"; this.btnSpNotEkle.Location = new System.Drawing.Point(20, 190); this.btnSpNotEkle.Size = new System.Drawing.Size(210, 35); this.btnSpNotEkle.BackColor = System.Drawing.Color.LightGreen;
            this.btnSpDersBasari.Text = "DERS BAŞARI RAPORU"; this.btnSpDersBasari.Location = new System.Drawing.Point(20, 230); this.btnSpDersBasari.Size = new System.Drawing.Size(210, 35);

            // 
            // grpSorgular (SAĞ PANEL - DÜZELTİLDİ)
            // 
            this.grpSorgular.Controls.Add(this.btnAdaArtan); this.grpSorgular.Controls.Add(this.btnSoyadAzalan);
            this.grpSorgular.Controls.Add(this.btnIlk3); this.grpSorgular.Controls.Add(this.btnABaslayan);
            this.grpSorgular.Controls.Add(this.btnNBiten); this.grpSorgular.Controls.Add(this.btnOrtUstu);
            this.grpSorgular.Controls.Add(this.btnDurumListe); this.grpSorgular.Controls.Add(this.btnGecenKalan);
            this.grpSorgular.Controls.Add(this.btnSpOgrenciDetay);
            this.grpSorgular.Controls.Add(this.btnSinav1Toplam);
            this.grpSorgular.Controls.Add(this.btnSinav1Ortalama);

            this.grpSorgular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.grpSorgular.Location = new System.Drawing.Point(600, 270);
            this.grpSorgular.Name = "grpSorgular";
            this.grpSorgular.Size = new System.Drawing.Size(300, 278);
            this.grpSorgular.TabIndex = 2;
            this.grpSorgular.TabStop = false;
            this.grpSorgular.Text = "Sorgular ve İstatistikler";

            // Buton Konumlarını Rahatlattım
            int col1 = 15, col2 = 155;
            int rowStart = 30; // Yukarıdan biraz daha boşluk bıraktım

            this.btnAdaArtan.Text = "Ada Göre (A-Z)"; this.btnAdaArtan.Location = new System.Drawing.Point(col1, rowStart); this.btnAdaArtan.Size = new System.Drawing.Size(130, 30);
            this.btnSoyadAzalan.Text = "Soyada (Z-A)"; this.btnSoyadAzalan.Location = new System.Drawing.Point(col2, rowStart); this.btnSoyadAzalan.Size = new System.Drawing.Size(130, 30);

            this.btnIlk3.Text = "İlk 3 Kayıt"; this.btnIlk3.Location = new System.Drawing.Point(col1, rowStart + 35); this.btnIlk3.Size = new System.Drawing.Size(130, 30);
            this.btnABaslayan.Text = "'A' ile Başlayan"; this.btnABaslayan.Location = new System.Drawing.Point(col2, rowStart + 35); this.btnABaslayan.Size = new System.Drawing.Size(130, 30);

            this.btnNBiten.Text = "'n' ile Biten"; this.btnNBiten.Location = new System.Drawing.Point(col1, rowStart + 70); this.btnNBiten.Size = new System.Drawing.Size(130, 30);
            this.btnOrtUstu.Text = "Ort. Üstü"; this.btnOrtUstu.Location = new System.Drawing.Point(col2, rowStart + 70); this.btnOrtUstu.Size = new System.Drawing.Size(130, 30);

            this.btnDurumListe.Text = "Durum"; this.btnDurumListe.Location = new System.Drawing.Point(col1, rowStart + 105); this.btnDurumListe.Size = new System.Drawing.Size(130, 30);
            this.btnGecenKalan.Text = "Geçen/Kalan"; this.btnGecenKalan.Location = new System.Drawing.Point(col2, rowStart + 105); this.btnGecenKalan.Size = new System.Drawing.Size(130, 30);

            this.btnSinav1Toplam.Text = "Sınav 1 Toplam"; this.btnSinav1Toplam.Location = new System.Drawing.Point(col1, rowStart + 140); this.btnSinav1Toplam.Size = new System.Drawing.Size(130, 30);
            this.btnSinav1Ortalama.Text = "Sınav 1 Ort."; this.btnSinav1Ortalama.Location = new System.Drawing.Point(col2, rowStart + 140); this.btnSinav1Ortalama.Size = new System.Drawing.Size(130, 30);

            this.btnSpOgrenciDetay.Text = "Seçili Öğrenci Detay"; this.btnSpOgrenciDetay.Location = new System.Drawing.Point(col1, 230); this.btnSpOgrenciDetay.Size = new System.Drawing.Size(270, 35); this.btnSpOgrenciDetay.BackColor = System.Drawing.Color.LightSkyBlue;

            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(888, 200);
            this.dataGridView1.TabIndex = 3;

            this.lblAra.Text = "Öğrenci Adı Ara  :"; this.lblAra.Location = new System.Drawing.Point(12, 15); this.lblAra.AutoSize = true;
            this.txtAraAd.Location = new System.Drawing.Point(170, 14); this.txtAraAd.Size = new System.Drawing.Size(200, 20);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 560);
            this.Controls.Add(this.txtAraAd);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.grpSorgular);
            this.Controls.Add(this.grpNotlar);
            this.Controls.Add(this.grpOgrenci);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci Sınav Takip Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grpOgrenci.ResumeLayout(false); this.grpOgrenci.PerformLayout();
            this.grpNotlar.ResumeLayout(false); this.grpNotlar.PerformLayout();
            this.grpSorgular.ResumeLayout(false);
            this.ResumeLayout(false); this.PerformLayout();
        }

        #endregion

        // Değişken Tanımları
        private System.Windows.Forms.GroupBox grpOgrenci;
        private System.Windows.Forms.Label lblID; private System.Windows.Forms.TextBox txtOgrenciID;
        private System.Windows.Forms.Label lblAd; private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad; private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblFoto; private System.Windows.Forms.TextBox txtFoto;
        private System.Windows.Forms.Label lblKulup; private System.Windows.Forms.ComboBox cmbKulup;
        private System.Windows.Forms.Button btnListele, btnEkle, btnSil, btnGuncelle;
        private System.Windows.Forms.Button btnTransactionOgrenciEkle, btnTransactionFotoGuncelle;

        private System.Windows.Forms.GroupBox grpNotlar;
        private System.Windows.Forms.Label lblDers; private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.Label lblSinav1; private System.Windows.Forms.TextBox txtSinav1;
        private System.Windows.Forms.Label lblSinav2; private System.Windows.Forms.TextBox txtSinav2;
        private System.Windows.Forms.Label lblSinav3; private System.Windows.Forms.TextBox txtSinav3;
        private System.Windows.Forms.Button btnSpNotEkle, btnSpDersBasari;

        private System.Windows.Forms.GroupBox grpSorgular;
        private System.Windows.Forms.Button btnAdaArtan, btnSoyadAzalan, btnIlk3, btnABaslayan, btnNBiten;
        private System.Windows.Forms.Button btnOrtUstu, btnDurumListe, btnGecenKalan, btnSpOgrenciDetay;
        private System.Windows.Forms.Button btnSinav1Toplam, btnSinav1Ortalama, btnEnYuksekOrt;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblAra; private System.Windows.Forms.TextBox txtAraAd;
    }
}