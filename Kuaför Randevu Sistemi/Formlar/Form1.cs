using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KuaforRandevu.Model;
using KuaforRandevu.Service;

namespace KuaforRandevu.Formlar
{
    public partial class Form1 : Form
    {
        private MusteriService musteriService = new MusteriService();
        private HizmetService hizmetService = new HizmetService();
        private RandevuService randevuService = new RandevuService();

        private int seciliMusteriId = 0;
        private int seciliHizmetId = 0;
        private int seciliRandevuId = 0;

        private TabControl tabControl;
        private DataGridView dgvMusteri, dgvHizmet, dgvRandevu;

        // Musteri kontrolleri
        private TextBox txtMusteriAd, txtMusteriTel, txtMusteriNot;

        // Hizmet kontrolleri
        private TextBox txtHizmetAd, txtHizmetSure, txtHizmetUcret;

        // Randevu kontrolleri
        private ComboBox cmbRandevuMusteri, cmbRandevuHizmet, cmbRandevuDurum;
        private DateTimePicker dtpRandevuTarih;
        private TextBox txtRandevuAciklama;

        public Form1()
        {
            ArayuzuOlustur();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DbBaglanti.VeritabaniniHazirla();
                TumListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabani baglanti veya kurulum hatasi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TumListeleriYenile()
        {
            List<Musteri> musteriler = musteriService.Listele();
            dgvMusteri.DataSource = null;
            dgvMusteri.DataSource = musteriler;

            cmbRandevuMusteri.DataSource = null;
            cmbRandevuMusteri.DataSource = musteriler;
            cmbRandevuMusteri.DisplayMember = "AdSoyad";
            cmbRandevuMusteri.ValueMember = "MusteriId";

            List<Hizmet> hizmetler = hizmetService.Listele();
            dgvHizmet.DataSource = null;
            dgvHizmet.DataSource = hizmetler;

            cmbRandevuHizmet.DataSource = null;
            cmbRandevuHizmet.DataSource = hizmetler;
            cmbRandevuHizmet.DisplayMember = "HizmetAdi";
            cmbRandevuHizmet.ValueMember = "HizmetId";

            dgvRandevu.DataSource = null;
            dgvRandevu.DataSource = randevuService.Listele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kuafor Randevu Sistemi";
            this.Size = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage tabRandevu = new TabPage("Randevular");
            TabPage tabMusteri = new TabPage("Musteriler");
            TabPage tabHizmet = new TabPage("Hizmetler");

            RandevuSekmesiniKur(tabRandevu);
            MusteriSekmesiniKur(tabMusteri);
            HizmetSekmesiniKur(tabHizmet);

            tabControl.TabPages.Add(tabRandevu);
            tabControl.TabPages.Add(tabMusteri);
            tabControl.TabPages.Add(tabHizmet);

            this.Controls.Add(tabControl);
        }

        // ================= RANDEVU EKRANI =================
        private void RandevuSekmesiniKur(TabPage sayfa)
        {
            Label lbl1 = new Label { Text = "Musteri:", Location = new Point(20, 22), AutoSize = true };
            cmbRandevuMusteri = new ComboBox { Location = new Point(120, 18), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lbl2 = new Label { Text = "Hizmet:", Location = new Point(20, 56), AutoSize = true };
            cmbRandevuHizmet = new ComboBox { Location = new Point(120, 52), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lbl3 = new Label { Text = "Tarih / Saat:", Location = new Point(20, 90), AutoSize = true };
            dtpRandevuTarih = new DateTimePicker { Location = new Point(120, 86), Width = 220, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };

            Label lbl4 = new Label { Text = "Durum:", Location = new Point(370, 22), AutoSize = true };
            cmbRandevuDurum = new ComboBox { Location = new Point(450, 18), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRandevuDurum.Items.AddRange(new object[] { "Beklemede", "Tamamlandi", "Iptal" });
            cmbRandevuDurum.SelectedIndex = 0;

            Label lbl5 = new Label { Text = "Aciklama:", Location = new Point(370, 56), AutoSize = true };
            txtRandevuAciklama = new TextBox { Location = new Point(450, 52), Width = 220 };

            Button btnEkle = new Button { Text = "Randevu Ekle", Location = new Point(120, 130), Width = 110, Height = 32 };
            Button btnGuncelle = new Button { Text = "Guncelle", Location = new Point(240, 130), Width = 110, Height = 32 };
            Button btnSil = new Button { Text = "Sil", Location = new Point(360, 130), Width = 110, Height = 32 };
            Button btnTemizle = new Button { Text = "Temizle", Location = new Point(480, 130), Width = 110, Height = 32 };

            btnEkle.Click += BtnRandevuEkle_Click;
            btnGuncelle.Click += BtnRandevuGuncelle_Click;
            btnSil.Click += BtnRandevuSil_Click;
            btnTemizle.Click += delegate { RandevuTemizle(); };

            dgvRandevu = new DataGridView
            {
                Location = new Point(20, 175),
                Size = new Size(860, 290),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvRandevu.CellClick += DgvRandevu_CellClick;

            sayfa.Controls.AddRange(new Control[] { lbl1, cmbRandevuMusteri, lbl2, cmbRandevuHizmet, lbl3, dtpRandevuTarih, lbl4, cmbRandevuDurum, lbl5, txtRandevuAciklama, btnEkle, btnGuncelle, btnSil, btnTemizle, dgvRandevu });
        }

        private void BtnRandevuEkle_Click(object sender, EventArgs e)
        {
            Randevu r = new Randevu
            {
                MusteriId = cmbRandevuMusteri.SelectedValue == null ? 0 : Convert.ToInt32(cmbRandevuMusteri.SelectedValue),
                HizmetId = cmbRandevuHizmet.SelectedValue == null ? 0 : Convert.ToInt32(cmbRandevuHizmet.SelectedValue),
                RandevuTarihi = dtpRandevuTarih.Value,
                Durum = cmbRandevuDurum.Text,
                Aciklama = txtRandevuAciklama.Text
            };

            string hata = randevuService.Ekle(r);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Randevu kaydedildi.");
            TumListeleriYenile();
            RandevuTemizle();
        }

        private void BtnRandevuGuncelle_Click(object sender, EventArgs e)
        {
            Randevu r = new Randevu
            {
                RandevuId = seciliRandevuId,
                MusteriId = cmbRandevuMusteri.SelectedValue == null ? 0 : Convert.ToInt32(cmbRandevuMusteri.SelectedValue),
                HizmetId = cmbRandevuHizmet.SelectedValue == null ? 0 : Convert.ToInt32(cmbRandevuHizmet.SelectedValue),
                RandevuTarihi = dtpRandevuTarih.Value,
                Durum = cmbRandevuDurum.Text,
                Aciklama = txtRandevuAciklama.Text
            };

            string hata = randevuService.Guncelle(r);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Randevu guncellendi.");
            TumListeleriYenile();
            RandevuTemizle();
        }

        private void BtnRandevuSil_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId <= 0)
            {
                MessageBox.Show("Silinecek randevuyu secin.");
                return;
            }

            randevuService.Sil(seciliRandevuId);
            MessageBox.Show("Randevu silindi.");
            TumListeleriYenile();
            RandevuTemizle();
        }

        private void DgvRandevu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRandevu.CurrentRow != null)
            {
                Randevu r = dgvRandevu.CurrentRow.DataBoundItem as Randevu;
                if (r != null)
                {
                    seciliRandevuId = r.RandevuId;
                    cmbRandevuMusteri.SelectedValue = r.MusteriId;
                    cmbRandevuHizmet.SelectedValue = r.HizmetId;
                    dtpRandevuTarih.Value = r.RandevuTarihi;
                    cmbRandevuDurum.Text = r.Durum;
                    txtRandevuAciklama.Text = r.Aciklama;
                }
            }
        }

        private void RandevuTemizle()
        {
            seciliRandevuId = 0;
            txtRandevuAciklama.Text = "";
            if (cmbRandevuDurum.Items.Count > 0) cmbRandevuDurum.SelectedIndex = 0;
        }

        // ================= MUSTERI EKRANI =================
        private void MusteriSekmesiniKur(TabPage sayfa)
        {
            Label lbl1 = new Label { Text = "Ad Soyad:", Location = new Point(20, 22), AutoSize = true };
            txtMusteriAd = new TextBox { Location = new Point(120, 18), Width = 220 };

            Label lbl2 = new Label { Text = "Telefon:", Location = new Point(20, 56), AutoSize = true };
            txtMusteriTel = new TextBox { Location = new Point(120, 52), Width = 220 };

            Label lbl3 = new Label { Text = "Notlar:", Location = new Point(20, 90), AutoSize = true };
            txtMusteriNot = new TextBox { Location = new Point(120, 86), Width = 220 };

            Button btnEkle = new Button { Text = "Musteri Ekle", Location = new Point(370, 18), Width = 110, Height = 30 };
            Button btnGuncelle = new Button { Text = "Guncelle", Location = new Point(490, 18), Width = 110, Height = 30 };
            Button btnSil = new Button { Text = "Sil", Location = new Point(370, 56), Width = 110, Height = 30 };
            Button btnTemizle = new Button { Text = "Temizle", Location = new Point(490, 56), Width = 110, Height = 30 };

            btnEkle.Click += BtnMusteriEkle_Click;
            btnGuncelle.Click += BtnMusteriGuncelle_Click;
            btnSil.Click += BtnMusteriSil_Click;
            btnTemizle.Click += delegate { MusteriTemizle(); };

            dgvMusteri = new DataGridView
            {
                Location = new Point(20, 135),
                Size = new Size(860, 330),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvMusteri.CellClick += DgvMusteri_CellClick;

            sayfa.Controls.AddRange(new Control[] { lbl1, txtMusteriAd, lbl2, txtMusteriTel, lbl3, txtMusteriNot, btnEkle, btnGuncelle, btnSil, btnTemizle, dgvMusteri });
        }

        private void BtnMusteriEkle_Click(object sender, EventArgs e)
        {
            Musteri m = new Musteri
            {
                AdSoyad = txtMusteriAd.Text.Trim(),
                Telefon = txtMusteriTel.Text.Trim(),
                Notlar = txtMusteriNot.Text.Trim()
            };

            string hata = musteriService.Ekle(m);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Musteri eklendi.");
            TumListeleriYenile();
            MusteriTemizle();
        }

        private void BtnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            Musteri m = new Musteri
            {
                MusteriId = seciliMusteriId,
                AdSoyad = txtMusteriAd.Text.Trim(),
                Telefon = txtMusteriTel.Text.Trim(),
                Notlar = txtMusteriNot.Text.Trim()
            };

            string hata = musteriService.Guncelle(m);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Musteri guncellendi.");
            TumListeleriYenile();
            MusteriTemizle();
        }

        private void BtnMusteriSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId <= 0)
            {
                MessageBox.Show("Silinecek musteriyi secin.");
                return;
            }

            musteriService.Sil(seciliMusteriId);
            MessageBox.Show("Musteri silindi.");
            TumListeleriYenile();
            MusteriTemizle();
        }

        private void DgvMusteri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMusteri.CurrentRow != null)
            {
                Musteri m = dgvMusteri.CurrentRow.DataBoundItem as Musteri;
                if (m != null)
                {
                    seciliMusteriId = m.MusteriId;
                    txtMusteriAd.Text = m.AdSoyad;
                    txtMusteriTel.Text = m.Telefon;
                    txtMusteriNot.Text = m.Notlar;
                }
            }
        }

        private void MusteriTemizle()
        {
            seciliMusteriId = 0;
            txtMusteriAd.Text = "";
            txtMusteriTel.Text = "";
            txtMusteriNot.Text = "";
        }

        // ================= HIZMET EKRANI =================
        private void HizmetSekmesiniKur(TabPage sayfa)
        {
            Label lbl1 = new Label { Text = "Hizmet Adi:", Location = new Point(20, 22), AutoSize = true };
            txtHizmetAd = new TextBox { Location = new Point(120, 18), Width = 220 };

            Label lbl2 = new Label { Text = "Sure (Dk):", Location = new Point(20, 56), AutoSize = true };
            txtHizmetSure = new TextBox { Location = new Point(120, 52), Width = 220 };

            Label lbl3 = new Label { Text = "Ucret (TL):", Location = new Point(20, 90), AutoSize = true };
            txtHizmetUcret = new TextBox { Location = new Point(120, 86), Width = 220 };

            Button btnEkle = new Button { Text = "Hizmet Ekle", Location = new Point(370, 18), Width = 110, Height = 30 };
            Button btnGuncelle = new Button { Text = "Guncelle", Location = new Point(490, 18), Width = 110, Height = 30 };
            Button btnSil = new Button { Text = "Sil", Location = new Point(370, 56), Width = 110, Height = 30 };
            Button btnTemizle = new Button { Text = "Temizle", Location = new Point(490, 56), Width = 110, Height = 30 };

            btnEkle.Click += BtnHizmetEkle_Click;
            btnGuncelle.Click += BtnHizmetGuncelle_Click;
            btnSil.Click += BtnHizmetSil_Click;
            btnTemizle.Click += delegate { HizmetTemizle(); };

            dgvHizmet = new DataGridView
            {
                Location = new Point(20, 135),
                Size = new Size(860, 330),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvHizmet.CellClick += DgvHizmet_CellClick;

            sayfa.Controls.AddRange(new Control[] { lbl1, txtHizmetAd, lbl2, txtHizmetSure, lbl3, txtHizmetUcret, btnEkle, btnGuncelle, btnSil, btnTemizle, dgvHizmet });
        }

        private void BtnHizmetEkle_Click(object sender, EventArgs e)
        {
            int sure;
            decimal ucret;
            int.TryParse(txtHizmetSure.Text.Trim(), out sure);
            decimal.TryParse(txtHizmetUcret.Text.Trim(), out ucret);

            Hizmet h = new Hizmet
            {
                HizmetAdi = txtHizmetAd.Text.Trim(),
                SureDakika = sure,
                Ucret = ucret
            };

            string hata = hizmetService.Ekle(h);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Hizmet eklendi.");
            TumListeleriYenile();
            HizmetTemizle();
        }

        private void BtnHizmetGuncelle_Click(object sender, EventArgs e)
        {
            int sure;
            decimal ucret;
            int.TryParse(txtHizmetSure.Text.Trim(), out sure);
            decimal.TryParse(txtHizmetUcret.Text.Trim(), out ucret);

            Hizmet h = new Hizmet
            {
                HizmetId = seciliHizmetId,
                HizmetAdi = txtHizmetAd.Text.Trim(),
                SureDakika = sure,
                Ucret = ucret
            };

            string hata = hizmetService.Guncelle(h);
            if (!string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(hata, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Hizmet guncellendi.");
            TumListeleriYenile();
            HizmetTemizle();
        }

        private void BtnHizmetSil_Click(object sender, EventArgs e)
        {
            if (seciliHizmetId <= 0)
            {
                MessageBox.Show("Silinecek hizmeti secin.");
                return;
            }

            hizmetService.Sil(seciliHizmetId);
            MessageBox.Show("Hizmet silindi.");
            TumListeleriYenile();
            HizmetTemizle();
        }

        private void DgvHizmet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHizmet.CurrentRow != null)
            {
                Hizmet h = dgvHizmet.CurrentRow.DataBoundItem as Hizmet;
                if (h != null)
                {
                    seciliHizmetId = h.HizmetId;
                    txtHizmetAd.Text = h.HizmetAdi;
                    txtHizmetSure.Text = h.SureDakika.ToString();
                    txtHizmetUcret.Text = h.Ucret.ToString();
                }
            }
        }

        private void HizmetTemizle()
        {
            seciliHizmetId = 0;
            txtHizmetAd.Text = "";
            txtHizmetSure.Text = "";
            txtHizmetUcret.Text = "";
        }
    }
}