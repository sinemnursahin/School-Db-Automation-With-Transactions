using System;
using System.IO;  
using System.Linq;
using System.Windows.Forms;
using System.Transactions; 
using System.Collections.Generic;

namespace SinavOgrenciEF
{
    public partial class Form1 : Form
    {
        // Soru 1: Context Oluşturma
        dbSinavOgrenciEntities2 db = new dbSinavOgrenciEntities2();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Soru 2: Form Yüklenirken Listeleme ve ComboBox Doldurma (Soru 237)
            cmbKulup.DataSource = db.TBLKULUPLER.ToList();
            cmbKulup.DisplayMember = "KULUPAD";
            cmbKulup.ValueMember = "KULUPID";

            cmbDers.DataSource = db.TBLDERSLER.ToList();
            cmbDers.DisplayMember = "DERSAD";
            cmbDers.ValueMember = "DERSID";

            OgrenciListele();
            ButonEventleriniAta();
        }

        // Eventleri elle bağlama (Designer hatası yaşamaman için)
        private void ButonEventleriniAta()
        {
            btnListele.Click += btnListele_Click;
            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnAdaArtan.Click += btnAdaArtan_Click;
            btnSoyadAzalan.Click += btnSoyadAzalan_Click;
            btnIlk3.Click += btnIlk3_Click;
            btnABaslayan.Click += btnABaslayan_Click;
            btnNBiten.Click += btnNBiten_Click;
            btnOrtUstu.Click += btnOrtUstu_Click;
            btnDurumListe.Click += btnDurumListe_Click;
            btnGecenKalan.Click += btnGecenKalan_Click;
            btnSinav1Toplam.Click += btnSinav1Toplam_Click;
            btnSinav1Ortalama.Click += btnSinav1Ortalama_Click;
            btnSpNotEkle.Click += btnSpNotEkle_Click;
            btnSpOgrenciDetay.Click += btnSpOgrenciDetay_Click;
            btnSpDersBasari.Click += btnSpDersBasari_Click;
            btnTransactionOgrenciEkle.Click += btnTransactionOgrenciEkle_Click;
            btnTransactionFotoGuncelle.Click += btnTransactionFotoGuncelle_Click;
            txtAraAd.TextChanged += txtAraAd_TextChanged;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        // --- ANA LİSTELEME METODU ---
        void OgrenciListele()
        {
            // Soru 2: Öğrencileri Listeleme
            // Soru 3: OgrenciFoto alanını gizleme (Burada seçmeyerek veya Visible=false yaparak)
            // Soru 10: Öğrenci ve Kulüp Join İşlemi (Navigation Property ile)
            var degerler = from x in db.TBLOGRENCI
                           select new
                           {
                               x.OgrenciID,
                               x.OgrenciAd,
                               x.OgrenciSoyad,
                               Kulup = x.TBLKULUPLER.KULUPAD // ID yerine Kulüp Adı (Join mantığı)
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        // ================= CRUD İŞLEMLERİ =================
        private void btnListele_Click(object sender, EventArgs e)
        {
            OgrenciListele();
        }

        // --- Soru 13: Öğrenci Ekleme ---
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                TBLOGRENCI o = new TBLOGRENCI
                {
                    OgrenciAd = txtAd.Text,
                    OgrenciSoyad = txtSoyad.Text,
                    OgrenciFoto = txtFoto.Text,
                    KulupID = Convert.ToInt32(cmbKulup.SelectedValue)
                };
                db.TBLOGRENCI.Add(o);
                db.SaveChanges();
                MessageBox.Show("Öğrenci Eklendi");
                // Soru 14: Ekleme sonrası Grid'i güncelleme
                OgrenciListele();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- Soru 15: Öğrenci Silme ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciID.Text)) return;
            int id = Convert.ToInt32(txtOgrenciID.Text);
            var ogr = db.TBLOGRENCI.Find(id);

            // Soru 15 (Devamı): Bulunamayan ID için uyarı
            if (ogr != null)
            {
                db.TBLOGRENCI.Remove(ogr);
                db.SaveChanges();
                MessageBox.Show("Silindi");
                OgrenciListele();
            }
            else
            {
                MessageBox.Show("Öğrenci Bulunamadı!");
            }
        }

        // --- Soru 16 & 17: Güncelleme ve Kontrol ---
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciID.Text)) return;
            int id = Convert.ToInt32(txtOgrenciID.Text);

            // Soru 17: Güncellemeden önce var mı kontrolü
            var ogr = db.TBLOGRENCI.Find(id);
            if (ogr != null)
            {
                ogr.OgrenciAd = txtAd.Text;
                ogr.OgrenciSoyad = txtSoyad.Text;
                ogr.OgrenciFoto = txtFoto.Text;
                ogr.KulupID = Convert.ToInt32(cmbKulup.SelectedValue);
                db.SaveChanges();
                MessageBox.Show("Güncellendi");
                OgrenciListele();
            }
            else
            {
                MessageBox.Show("Kayıt bulunamadı!");
            }
        }


        // --- Soru 19: TextChanged ile Anlık Arama ---
        private void txtAraAd_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .Where(x => x.OgrenciAd.Contains(txtAraAd.Text))
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        // --- Soru 20: Ada Göre Artan Sıralama ---
        private void btnAdaArtan_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .OrderBy(x => x.OgrenciAd)
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        // --- Soru 21: Soyada Göre Azalan Sıralama ---
        private void btnSoyadAzalan_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .OrderByDescending(x => x.OgrenciSoyad)
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        // --- Soru 22: İlk 3 Kayıt (Take) ---
        private void btnIlk3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .Take(3)
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        // --- Soru 24: 'A' ile Başlayanlar ---
        private void btnABaslayan_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .Where(x => x.OgrenciAd.StartsWith("A"))
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        // --- Soru 25: 'n' ile Bitenler ---
        private void btnNBiten_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI
                .Where(x => x.OgrenciAd.EndsWith("n"))
                .Select(x => new { x.OgrenciID, x.OgrenciAd, x.OgrenciSoyad, Kulup = x.TBLKULUPLER.KULUPAD })
                .ToList();
        }

        

        // --- Soru 26: Sınav 1 Toplamı (Sum) ---
        private void btnSinav1Toplam_Click(object sender, EventArgs e)
        {
            var toplam = db.TBLNOTLAR.Sum(x => x.SINAV1);
            MessageBox.Show("Toplam: " + toplam);
        }

        // --- Soru 27: Sınav 1 Ortalaması (Average) ---
        private void btnSinav1Ortalama_Click(object sender, EventArgs e)
        {
            var ort = db.TBLNOTLAR.Average(x => x.SINAV1);
            MessageBox.Show("Ortalama: " + ort);
        }

        // --- Soru 28: Ortalamanın Üstündekiler ---
        private void btnOrtUstu_Click(object sender, EventArgs e)
        {
            var genOrt = db.TBLNOTLAR.Average(x => x.ORTALAMA);
            dataGridView1.DataSource = db.TBLNOTLAR
                .Where(x => x.ORTALAMA > genOrt)
                .Select(x => new { x.TBLOGRENCI.OgrenciAd, x.ORTALAMA, Durum = x.DURUM == true ? "GEÇTİ" : "KALDI" })
                .ToList();
        }

        // --- Soru 29: Durum Listesi (Anonim Tip) ---
        private void btnDurumListe_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLNOTLAR.Select(x => new
            {
                Ogrenci = x.TBLOGRENCI.OgrenciAd,
                x.ORTALAMA,
                Durum = x.DURUM == true ? "GEÇTİ" : "KALDI"
            }).ToList();
        }

        // --- Soru 30 (Kısmen): Geçen/Kalan Listesi ---
        private void btnGecenKalan_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLNOTLAR.Select(x => new
            {
                x.TBLOGRENCI.OgrenciAd,
                Ders = x.TBLDERSLER.DERSAD,
                Durum = x.DURUM == true ? "GEÇTİ" : "KALDI"
            }).ToList();
        }

        // ================= STORED PROCEDURE & TRANSACTION =================

        // --- Soru 30 (SP): Kontrollü Not Ekleme SP'si ---
        private void btnSpNotEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciID.Text)) return;
            try
            {
                db.sp_NotEkleKontrollu(Convert.ToInt32(txtOgrenciID.Text), Convert.ToInt32(cmbDers.SelectedValue),
                    Convert.ToInt32(txtSinav1.Text), Convert.ToInt32(txtSinav2.Text), Convert.ToInt32(txtSinav3.Text));
                MessageBox.Show("Not Eklendi (SP)");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- Soru 31: Öğrenci Detay SP ---
        private void btnSpOgrenciDetay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciID.Text)) return;
            int id = Convert.ToInt32(txtOgrenciID.Text);
            dataGridView1.DataSource = db.sp_OgrenciDetayGetir(id).ToList();
        }

        // --- Soru 32: Ders Başarı Raporu SP ---
        private void btnSpDersBasari_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.sp_DersBasariRaporu(Convert.ToInt32(cmbDers.SelectedValue)).ToList();
        }

        // --- Soru 41: Transaction ile Öğrenci Ekleme ---
        private void btnTransactionOgrenciEkle_Click(object sender, EventArgs e)
        {
            using (TransactionScope ts = new TransactionScope())
            {
                try
                {
                    TBLOGRENCI o = new TBLOGRENCI { OgrenciAd = txtAd.Text, OgrenciSoyad = txtSoyad.Text };
                    db.TBLOGRENCI.Add(o);
                    db.SaveChanges();
                    ts.Complete(); // Commit
                    MessageBox.Show("Transaction Başarılı");
                    OgrenciListele();
                }
                catch { MessageBox.Show("Hata - Rollback Yapıldı"); }
            }
        }

        // --- Soru 45: Transaction + File.Exists Kontrolü ---
        private void btnTransactionFotoGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciID.Text)) return;
            using (TransactionScope ts = new TransactionScope())
            {
                try
                {
                    int id = Convert.ToInt32(txtOgrenciID.Text);
                    var ogr = db.TBLOGRENCI.Find(id);

                    // Soru 45: Dosya var mı kontrolü (System.IO.File.Exists)
                    if (File.Exists(txtFoto.Text))
                    {
                        ogr.OgrenciFoto = txtFoto.Text;
                        db.SaveChanges();
                        ts.Complete(); // Dosya varsa işlemi onayla
                        MessageBox.Show("Foto Güncellendi");
                    }
                    else MessageBox.Show("Dosya Yok - İşlem İptal (Rollback)");
                }
                catch { }
            }
            OgrenciListele();
        }

        // Grid Tıklama Olayı (Verileri kutulara taşıma)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtOgrenciID.Text = dataGridView1.Rows[e.RowIndex].Cells["OgrenciID"].Value?.ToString();
                txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells["OgrenciAd"].Value?.ToString();
                txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells["OgrenciSoyad"].Value?.ToString();
            }
        }
    }
}