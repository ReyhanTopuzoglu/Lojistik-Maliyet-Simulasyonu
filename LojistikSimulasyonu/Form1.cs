using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LojistikSimulasyonu
{
    public partial class Form1 : Form
    {
        private readonly LojistikYoneticisi _yonetici = new LojistikYoneticisi();

        private ComboBox cmbGonderiTipi, cmbIncoterms, cmbUrunKategori, cmbOzelTur;
        private NumericUpDown nudAgirlik, nudMalBedeli, nudEn, nudBoy, nudYukseklik, nudMesafe, nudOzelDeger;
        private Button btnHesapla, btnHavuzaEkle;
        private DataGridView dgvSonuclar, dgvHavuz;
        private RichTextBox rtbRapor;
        private Label lblDurum;
        public Form1()
        {
            InitializeComponent();
            ModernArayuzuKur();
            SecenekleriDoldur();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void ModernArayuzuKur()
        {
            this.Controls.Clear();

            this.Text = "Çok Modlu Lojistik & Gümrük Maliyet Simülatörü";
            this.Size = new Size(1360, 800);
            this.MinimumSize = new Size(1250, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            
            Panel solPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(430, 700),
                BackColor = Color.White,
                Padding = new Padding(20),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            solPanel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, solPanel.ClientRectangle,
                    Color.FromArgb(226, 232, 240), ButtonBorderStyle.Solid);
            };

            Label lblBaslik = new Label
            {
                Text = "Gönderi ve Rota Bilgileri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 18),
                AutoSize = true
            };
            solPanel.Controls.Add(lblBaslik);

            int y = 62;
            solPanel.Controls.Add(EtiketOlustur("Gönderi Tipi", 20, y));
            cmbGonderiTipi = ComboOlustur(20, y + 22, 390);
            solPanel.Controls.Add(cmbGonderiTipi);
            y += 62;

            solPanel.Controls.Add(EtiketOlustur("Ağırlık (kg)", 20, y));
            nudAgirlik = SayiKutusuOlustur(20, y + 22, 185, 2, 100000, 150);
            solPanel.Controls.Add(nudAgirlik);

            solPanel.Controls.Add(EtiketOlustur("Mal Bedeli (TL)", 225, y));
            nudMalBedeli = SayiKutusuOlustur(225, y + 22, 185, 2, 10000000, 50000);
            solPanel.Controls.Add(nudMalBedeli);
            y += 62;

            solPanel.Controls.Add(EtiketOlustur("En / Boy / Yükseklik (cm)", 20, y));
            nudEn = SayiKutusuOlustur(20, y + 22, 120, 0, 2000, 80);
            nudBoy = SayiKutusuOlustur(155, y + 22, 120, 0, 2000, 120);
            nudYukseklik = SayiKutusuOlustur(290, y + 22, 120, 0, 2000, 100);
            solPanel.Controls.AddRange(new Control[] { nudEn, nudBoy, nudYukseklik });
            y += 62;

            solPanel.Controls.Add(EtiketOlustur("Mesafe (km)", 20, y));
            nudMesafe = SayiKutusuOlustur(20, y + 22, 120, 0, 30000, 1200);
            solPanel.Controls.Add(nudMesafe);

            solPanel.Controls.Add(EtiketOlustur("Incoterms", 155, y));
            cmbIncoterms = ComboOlustur(155, y + 22, 120);
            solPanel.Controls.Add(cmbIncoterms);

            solPanel.Controls.Add(EtiketOlustur("Ürün Kategorisi", 290, y));
            cmbUrunKategori = ComboOlustur(290, y + 22, 120);
            solPanel.Controls.Add(cmbUrunKategori);
            y += 62;

            solPanel.Controls.Add(EtiketOlustur("Özel Değer (İsteğe Bağlı / Kurala Göre)", 20, y));
            cmbOzelTur = ComboOlustur(20, y + 22, 260);
            nudOzelDeger = SayiKutusuOlustur(290, y + 22, 120, 1, 100, 0);
            nudOzelDeger.Minimum = -50;
            solPanel.Controls.AddRange(new Control[] { cmbOzelTur, nudOzelDeger });
            y += 80;

            btnHesapla = new Button
            {
                Text = "Modları Karşılaştır ve Hesapla",
                Location = new Point(20, y),
                Size = new Size(390, 48),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHesapla.FlatAppearance.BorderSize = 0;
            btnHesapla.Click += BtnHesapla_Click;
            solPanel.Controls.Add(btnHesapla);
            y += 62;

            btnHavuzaEkle = new Button
            {
                Text = "Sevkiyat Havuzuna Ekle",
                Location = new Point(20, y),
                Size = new Size(390, 44),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnHavuzaEkle.FlatAppearance.BorderSize = 0;
            btnHavuzaEkle.Click += BtnHavuzaEkle_Click;
            solPanel.Controls.Add(btnHavuzaEkle);

            this.Controls.Add(solPanel);

            TabControl tabControl = new TabControl
            {
                Location = new Point(470, 20),
                Size = new Size(855, 700),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            TabPage tabSimulasyon = new TabPage("Mod Karşılaştırma & Simülasyon")
            {
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            dgvSonuclar = TabloOlustur(new Point(15, 15), new Size(815, 330));
            dgvSonuclar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tabSimulasyon.Controls.Add(dgvSonuclar);

            Label lblRapor = new Label
            {
                Text = "Simülasyon Analiz & Kural Raporu",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(15, 360),
                AutoSize = true
            };
            tabSimulasyon.Controls.Add(lblRapor);

            rtbRapor = new RichTextBox
            {
                Location = new Point(15, 388),
                Size = new Size(815, 255),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F),
                ReadOnly = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            tabSimulasyon.Controls.Add(rtbRapor);

            TabPage tabHavuz = new TabPage("Kayıtlı Sevkiyat Havuzu")
            {
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            dgvHavuz = TabloOlustur(Point.Empty, Size.Empty);
            dgvHavuz.Dock = DockStyle.Fill;
            tabHavuz.Controls.Add(dgvHavuz);

            tabControl.TabPages.Add(tabSimulasyon);
            tabControl.TabPages.Add(tabHavuz);
            this.Controls.Add(tabControl);

            Panel durumPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            lblDurum = new Label
            {
                Padding = new Padding(10, 0, 0, 0),
                Text = "  Hazır — Gönderi bilgilerini girip 'Modları Karşılaştır' butonuna tıklayın.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9F)
            };
            durumPanel.Controls.Add(lblDurum);
            this.Controls.Add(durumPanel);
        }
        private void SecenekleriDoldur()
        {
            cmbGonderiTipi.DataSource = Enum.GetValues(typeof(GonderiTipi));
            cmbIncoterms.DataSource = new[]
            {
    new { Deger = Incoterms.EXW, Metin = "EXW - İş Yerinde Teslim" },
    new { Deger = Incoterms.FOB, Metin = "FOB - Gemide Teslim" },
    new { Deger = Incoterms.CIF, Metin = "CIF - Mal+Sigorta+Navlun" },
    new { Deger = Incoterms.DDP, Metin = "DDP - Gümrük Ödenmiş" }
};
            cmbIncoterms.DisplayMember = "Metin";
            cmbIncoterms.ValueMember = "Deger";
            cmbIncoterms.SelectedValue = Incoterms.CIF;
            cmbUrunKategori.DataSource = Enum.GetValues(typeof(UrunKategorisi));
            cmbOzelTur.DataSource = Enum.GetValues(typeof(OzelDegerTuru));

            cmbIncoterms.SelectedItem = Incoterms.CIF;
            cmbUrunKategori.SelectedItem = UrunKategorisi.Elektronik;
            cmbIncoterms.DropDownWidth = 220;
        }

        private Gonderi FormdanGonderiOlustur()
        {
            Gonderi g = _yonetici.GonderiOlustur((GonderiTipi)cmbGonderiTipi.SelectedItem);
            g.AgirlikKg = (double)nudAgirlik.Value;
            g.MalBedeliTL = nudMalBedeli.Value;
            g.EnCm = (double)nudEn.Value;
            g.BoyCm = (double)nudBoy.Value;
            g.YukseklikCm = (double)nudYukseklik.Value;
            g.MesafeKm = (double)nudMesafe.Value;
            g.Incoterm = (Incoterms)cmbIncoterms.SelectedValue;
            g.Kategori = (UrunKategorisi)cmbUrunKategori.SelectedItem;
            g.OzelTur = (OzelDegerTuru)cmbOzelTur.SelectedItem;
            g.OzelDeger = (double)nudOzelDeger.Value;
            return g;
        }

        private void BtnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                Gonderi g = FormdanGonderiOlustur();
                var (sonuclar, uyarilar) = _yonetici.TumModlariKarsilastir(g);

                dgvSonuclar.DataSource = null;
                dgvSonuclar.DataSource = sonuclar;
                if (dgvSonuclar.Columns.Count > 0)
                {
                    dgvSonuclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvSonuclar.Columns["ModAdi"].HeaderText = "Taşıma Modu";
                    dgvSonuclar.Columns["ModAdi"].Width = 140;

                    dgvSonuclar.Columns["NavlunUcreti"].HeaderText = "Navlun (TL)";
                    dgvSonuclar.Columns["NavlunUcreti"].Width = 90;

                    dgvSonuclar.Columns["GumrukVergisi"].HeaderText = "Gümrük (TL)";
                    dgvSonuclar.Columns["GumrukVergisi"].Width = 90;

                    dgvSonuclar.Columns["SigortaUcreti"].HeaderText = "Sigorta (TL)";
                    dgvSonuclar.Columns["SigortaUcreti"].Width = 85;

                    dgvSonuclar.Columns["EkHizmetUcreti"].HeaderText = "Ek (TL)";
                    dgvSonuclar.Columns["EkHizmetUcreti"].Width = 70;

                    dgvSonuclar.Columns["ToplamMaliyet"].HeaderText = "Toplam (TL)";
                    dgvSonuclar.Columns["ToplamMaliyet"].Width = 95;

                    dgvSonuclar.Columns["TahminiGun"].HeaderText = "Gün";
                    dgvSonuclar.Columns["TahminiGun"].Width = 45;

                    dgvSonuclar.Columns["Aciklama"].HeaderText = "Açıklama";
                    dgvSonuclar.Columns["Aciklama"].Width = 340;
                }

                rtbRapor.Clear();
                rtbRapor.AppendText($"=== SİMÜLASYON RAPORU ({DateTime.Now:HH:mm:ss}) ===\n");
                rtbRapor.AppendText(g.RaporSatiriGetir() + "\n");
                rtbRapor.AppendText(new string('-', 68) + "\n");

                if (sonuclar.Any())
                {
                    var enUcuz = _yonetici.EnEkonomikMod(sonuclar);
                    var enHizli = _yonetici.EnHizliMod(sonuclar);
                    rtbRapor.AppendText($"★ En Ekonomik Mod : {enUcuz.ModAdi} ({enUcuz.ToplamMaliyet:N2} TL)\n");
                    rtbRapor.AppendText($"⚡ En Hızlı Mod    : {enHizli.ModAdi} ({enHizli.TahminiGun} Gün)\n");

                    rtbRapor.AppendText("\n--- MOD ÖZETLERİ ---\n");
                    foreach (IRaporlanabilir satir in sonuclar)
                        rtbRapor.AppendText("• " + satir.RaporSatiriGetir() + "\n");
                }

                if (uyarilar.Any())
                {
                    rtbRapor.AppendText("\n--- KURAL UYARILARI / ELENEN MODLAR ---\n");
                    foreach (var u in uyarilar)
                        rtbRapor.AppendText("• " + u + "\n");
                }

                lblDurum.Text = $"  Hesaplama tamamlandı: {sonuclar.Count} uygun mod listelendi.";
            }
            catch (LojistikKuralHatasi ex)
            {
                MessageBox.Show(ex.Message, "Kural Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblDurum.Text = "  Uyarı: " + ex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHavuzaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Gonderi g = FormdanGonderiOlustur();
                _yonetici.HavuzaEkle(g);

                dgvHavuz.DataSource = null;
                dgvHavuz.DataSource = _yonetici.KayitliHavuz.Select(x => new
                {
                    ID = x.Id,
                    Tip = x.Tip,
                    Kategori = x.Kategori,
                    Incoterm = x.Incoterm,
                    Agirlik_kg = x.AgirlikKg,
                    Desi = Math.Round(x.Desi, 2),
                    Mesafe_km = x.MesafeKm,
                    Mal_Bedeli = x.MalBedeliTL
                }).ToList();

                if (dgvHavuz.Columns.Count > 0)
                {
                    dgvHavuz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvHavuz.Columns["ID"].HeaderText = "ID";
                    dgvHavuz.Columns["ID"].Width = 80;

                    dgvHavuz.Columns["Tip"].HeaderText = "Gönderi Tipi";
                    dgvHavuz.Columns["Tip"].Width = 125;

                    dgvHavuz.Columns["Kategori"].HeaderText = "Kategori";
                    dgvHavuz.Columns["Kategori"].Width = 100;

                    dgvHavuz.Columns["Incoterm"].HeaderText = "Incoterm";
                    dgvHavuz.Columns["Incoterm"].Width = 80;

                    dgvHavuz.Columns["Agirlik_kg"].HeaderText = "Ağırlık (kg)";
                    dgvHavuz.Columns["Agirlik_kg"].Width = 95;

                    dgvHavuz.Columns["Desi"].HeaderText = "Desi";
                    dgvHavuz.Columns["Desi"].Width = 75;

                    dgvHavuz.Columns["Mesafe_km"].HeaderText = "Mesafe (km)";
                    dgvHavuz.Columns["Mesafe_km"].Width = 105;

                    dgvHavuz.Columns["Mal_Bedeli"].HeaderText = "Mal Bedeli (TL)";
                    dgvHavuz.Columns["Mal_Bedeli"].Width = 135;
                }

                lblDurum.Text = $"  Gönderi ({g.Id}) sevkiyat havuzuna eklendi. Toplam kayıt: {_yonetici.KayitliHavuz.Count}";
            }
            catch (LojistikKuralHatasi ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private Label EtiketOlustur(string text, int x, int y) => new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        private ComboBox ComboOlustur(int x, int y, int w) => new ComboBox
        {
            Location = new Point(x, y),
            Size = new Size(w, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat
        };

        private NumericUpDown SayiKutusuOlustur(int x, int y, int w, int dec, decimal max, decimal def) => new NumericUpDown
        {
            Location = new Point(x, y),
            Size = new Size(w, 28),
            DecimalPlaces = dec,
            Maximum = max,
            Value = def
        };

        private DataGridView TabloOlustur(Point loc, Size size)
        {
            var dgv = new DataGridView
            {
                Location = loc,
                Size = size,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return dgv;
        }
        
    }
}
