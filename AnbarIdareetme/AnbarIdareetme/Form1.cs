using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AnbarIdareetme
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        const int EM_SETCUEBANNER = 0x1501;

        List<Mehsul> mehsullar = new List<Mehsul>();
        List<Hereket> hereketler = new List<Hereket>();
        string mehsulFayl = Path.Combine(Application.StartupPath, "mehsullar.txt");
        string hereketFayl = Path.Combine(Application.StartupPath, "hereketler.txt");
        CultureInfo ci = CultureInfo.InvariantCulture;
        bool yuklenir;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTarix.Text = "Bu gün: " + DateTime.Now.ToString("dd.MM.yyyy");

            Ipucu(txtAd, "Məsələn: Samsung Galaxy A54 telefonu");
            Ipucu(txtKod, "Boş qalsa avtomatik verilir");
            Ipucu(txtYer, "Məsələn: A-12");
            Ipucu(txtTechizatci, "Təchizatçı şirkətin adı");
            Ipucu(txtQeyd, "Əlavə məlumat (istəyə bağlı)");
            Ipucu(txtAxtar, "Kod, ad, təchizatçı və ya rəf üzrə axtar...");
            Ipucu(txtHQeyd, "Qaimə nömrəsi və ya qeyd (istəyə bağlı)");
            Ipucu(txtHAxtar, "Məhsul və ya qeyd üzrə axtar...");

            Yukle();
            DeyerGoster();
            AnbarGoster();
            HereketGoster();
        }

        void Ipucu(TextBox t, string metn)
        {
            SendMessage(t.Handle, EM_SETCUEBANNER, (IntPtr)1, metn);
        }

        private void btnElave_Click(object sender, EventArgs e)
        {
            if (!Yoxla(null)) return;
            string kod = txtKod.Text.Trim();
            Mehsul m = new Mehsul();
            m.Kod = kod == "" ? YeniKod() : kod;
            Doldur(m);
            m.Miqdar = (int)numMiqdar.Value;
            mehsullar.Add(m);
            Saxla();
            AnbarGoster();
            Temizle();
            MessageBox.Show("Məhsul anbara əlavə olundu.");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Mehsul m = Secilmis();
            if (m == null)
            {
                MessageBox.Show("Cədvəldən məhsul seçin.");
                return;
            }
            if (!Yoxla(m)) return;
            string kod = txtKod.Text.Trim();
            m.Kod = kod == "" ? m.Kod : kod;
            Doldur(m);
            m.Miqdar = (int)numMiqdar.Value;
            Saxla();
            AnbarGoster();
            Temizle();
            MessageBox.Show("Məlumatlar yeniləndi.");
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Mehsul m = Secilmis();
            if (m == null)
            {
                MessageBox.Show("Cədvəldən məhsul seçin.");
                return;
            }
            if (MessageBox.Show("\"" + m.Ad + "\" anbardan silinsin?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            mehsullar.Remove(m);
            Saxla();
            AnbarGoster();
            Temizle();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            AnbarGoster();
        }

        private void Filtr_Changed(object sender, EventArgs e)
        {
            AnbarGoster();
        }

        private void Deyer_ValueChanged(object sender, EventArgs e)
        {
            DeyerGoster();
        }

        private void dgvAnbar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Mehsul m = Secilmis();
            if (m == null) return;
            txtAd.Text = m.Ad;
            txtKod.Text = m.Kod;
            cmbKateqoriya.SelectedItem = m.Kateqoriya;
            cmbVahid.SelectedItem = m.Vahid;
            txtYer.Text = m.Yer;
            numMiqdar.Value = Math.Min(m.Miqdar, numMiqdar.Maximum);
            numMinimum.Value = Math.Min(m.Minimum, numMinimum.Maximum);
            numAlis.Value = Math.Min(m.AlisQiymeti, numAlis.Maximum);
            numSatis.Value = Math.Min(m.SatisQiymeti, numSatis.Maximum);
            txtTechizatci.Text = m.Techizatci;
            txtQeyd.Text = m.Qeyd;
            DeyerGoster();
        }

        private void dgvAnbar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvAnbar.Columns[e.ColumnIndex].Name != "Veziyyet") return;
            string v = Convert.ToString(e.Value);
            e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            if (v == "Bitib") e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            else if (v == "Az qalıb") e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
            else e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
        }

        private void cmbMehsul_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            QiymetiYenile();
            MeblegHesabla();
        }

        private void rbNov_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;
            if (rbMedaxil.Checked)
            {
                btnTesdiq.Text = "Mədaxil et";
                btnTesdiq.BackColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                btnTesdiq.Text = "Məxaric et";
                btnTesdiq.BackColor = Color.FromArgb(79, 70, 229);
            }
            QiymetiYenile();
            MeblegHesabla();
        }

        private void Hesabla_ValueChanged(object sender, EventArgs e)
        {
            MeblegHesabla();
        }

        private void btnTesdiq_Click(object sender, EventArgs e)
        {
            Mehsul m = cmbMehsul.SelectedItem as Mehsul;
            if (m == null)
            {
                MessageBox.Show("Məhsul seçin.");
                return;
            }
            int say = (int)numHMiqdar.Value;
            bool daxil = rbMedaxil.Checked;
            if (!daxil && say > m.Miqdar)
            {
                MessageBox.Show("Anbarda kifayət qədər məhsul yoxdur. Mövcud: " + m.Miqdar + " " + m.Vahid);
                return;
            }
            string qeyd = txtHQeyd.Text.Trim().Replace("|", "/");
            m.Miqdar += daxil ? say : -say;
            hereketler.Add(new Hereket
            {
                Tarix = DateTime.Now,
                MehsulAd = m.Ad,
                Novu = daxil ? "Mədaxil" : "Məxaric",
                Miqdar = say,
                Qiymet = numHQiymet.Value,
                Mebleg = numHQiymet.Value * say,
                Qaliq = m.Miqdar,
                Qeyd = qeyd == "" ? "-" : qeyd
            });
            Saxla();
            AnbarGoster();
            HereketGoster();
            numHMiqdar.Value = 1;
            txtHQeyd.Clear();
            MessageBox.Show((daxil ? "Mədaxil" : "Məxaric") + " qeydə alındı. İndi anbarda: " + m.Miqdar + " " + m.Vahid);
            if (!daxil && m.Veziyyet != "Normal")
            {
                MessageBox.Show(m.Veziyyet == "Bitib"
                    ? "\"" + m.Ad + "\" anbarda bitdi."
                    : "\"" + m.Ad + "\" azalıb. Qalıq: " + m.Miqdar + " " + m.Vahid + " (minimum " + m.Minimum + ").",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HereketFiltr_Changed(object sender, EventArgs e)
        {
            HereketGoster();
        }

        private void dgvHereket_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvHereket.Columns[e.ColumnIndex].Name != "Novu") return;
            e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Mədaxil" ? Color.FromArgb(22, 163, 74) : Color.FromArgb(79, 70, 229);
        }

        Mehsul Secilmis()
        {
            if (dgvAnbar.SelectedRows.Count == 0) return null;
            return dgvAnbar.SelectedRows[0].DataBoundItem as Mehsul;
        }

        bool Xeberdar(string metn, Control c)
        {
            MessageBox.Show(metn, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            c.Focus();
            return false;
        }

        bool Yoxla(Mehsul cari)
        {
            if (txtAd.Text.Trim().Length < 2) return Xeberdar("Məhsulun adını yazın.", txtAd);
            string kod = txtKod.Text.Trim();
            if (kod != "" && mehsullar.Any(m => m != cari && m.Kod.Equals(kod, StringComparison.OrdinalIgnoreCase)))
                return Xeberdar("Bu kodla məhsul artıq var.", txtKod);
            if (cmbKateqoriya.SelectedIndex <= 0) return Xeberdar("Kateqoriyanı seçin.", cmbKateqoriya);
            if (cmbVahid.SelectedIndex <= 0) return Xeberdar("Ölçü vahidini seçin.", cmbVahid);
            if (numAlis.Value <= 0) return Xeberdar("Alış qiymətini yazın.", numAlis);
            if (numSatis.Value < numAlis.Value) return Xeberdar("Satış qiyməti alış qiymətindən aşağı ola bilməz.", numSatis);
            return true;
        }

        void Doldur(Mehsul m)
        {
            m.Ad = txtAd.Text.Trim().Replace("|", "/");
            m.Kateqoriya = cmbKateqoriya.Text;
            m.Vahid = cmbVahid.Text;
            m.Yer = txtYer.Text.Trim().Replace("|", "/");
            m.Minimum = (int)numMinimum.Value;
            m.AlisQiymeti = numAlis.Value;
            m.SatisQiymeti = numSatis.Value;
            m.Techizatci = txtTechizatci.Text.Trim().Replace("|", "/");
            m.Qeyd = txtQeyd.Text.Trim().Replace("|", "/");
        }

        string YeniKod()
        {
            int max = 0;
            foreach (Mehsul m in mehsullar)
            {
                Match r = Regex.Match(m.Kod, @"^PRD-(\d+)$");
                if (r.Success) max = Math.Max(max, int.Parse(r.Groups[1].Value));
            }
            return "PRD-" + (max + 1).ToString("0000");
        }

        void Temizle()
        {
            txtAd.Clear();
            txtKod.Clear();
            txtYer.Clear();
            txtTechizatci.Clear();
            txtQeyd.Clear();
            cmbKateqoriya.SelectedIndex = 0;
            cmbVahid.SelectedIndex = 0;
            numMiqdar.Value = 0;
            numMinimum.Value = 0;
            numAlis.Value = 0;
            numSatis.Value = 0;
            dgvAnbar.ClearSelection();
            DeyerGoster();
        }

        void DeyerGoster()
        {
            lblDeyer.Text = (numMiqdar.Value * numAlis.Value).ToString("N2") + " AZN";
            lblMenfeet.Text = "Mənfəət: " + (numSatis.Value - numAlis.Value).ToString("N2") + " AZN";
            lblMenfeet.ForeColor = numSatis.Value < numAlis.Value ? Color.FromArgb(220, 38, 38) : Color.FromArgb(30, 41, 59);
        }

        bool Icerir(string metn, string axtaris)
        {
            return (metn ?? "").IndexOf(axtaris, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        void AnbarGoster()
        {
            string a = txtAxtar.Text.Trim();
            string kat = cmbFiltrKateqoriya.SelectedIndex > 0 ? cmbFiltrKateqoriya.Text : "";
            string vez = cmbFiltrVeziyyet.SelectedIndex > 0 ? cmbFiltrVeziyyet.Text : "";
            List<Mehsul> siyahi = mehsullar
                .Where(m => a == "" || Icerir(m.Kod, a) || Icerir(m.Ad, a) || Icerir(m.Techizatci, a) || Icerir(m.Yer, a))
                .Where(m => kat == "" || m.Kateqoriya == kat)
                .Where(m => vez == "" || m.Veziyyet == vez)
                .OrderBy(m => m.Ad)
                .ToList();

            dgvAnbar.DataSource = null;
            dgvAnbar.DataSource = siyahi;
            dgvAnbar.Columns["Ad"].FillWeight = 220;
            dgvAnbar.Columns["Kod"].FillWeight = 90;
            dgvAnbar.Columns["Kateqoriya"].FillWeight = 110;
            dgvAnbar.Columns["Miqdar"].FillWeight = 70;
            dgvAnbar.Columns["Vahid"].FillWeight = 65;
            dgvAnbar.Columns["Yer"].FillWeight = 60;
            dgvAnbar.Columns["AlisQiymeti"].DefaultCellStyle.Format = "N2";
            dgvAnbar.Columns["SatisQiymeti"].DefaultCellStyle.Format = "N2";
            dgvAnbar.Columns["Deyer"].DefaultCellStyle.Format = "N2";
            dgvAnbar.ClearSelection();

            lblK1Deyer.Text = mehsullar.Count.ToString();
            lblK2Deyer.Text = mehsullar.Sum(m => m.Deyer).ToString("N2") + " AZN";
            lblK3Deyer.Text = mehsullar.Count(m => m.Veziyyet == "Az qalıb").ToString();
            lblK4Deyer.Text = mehsullar.Count(m => m.Veziyyet == "Bitib").ToString();

            MehsulSiyahisiYenile();
        }

        void MehsulSiyahisiYenile()
        {
            Mehsul evvelki = cmbMehsul.SelectedItem as Mehsul;
            string kod = evvelki == null ? null : evvelki.Kod;
            yuklenir = true;
            cmbMehsul.DataSource = null;
            cmbMehsul.DisplayMember = "Gorunus";
            cmbMehsul.DataSource = mehsullar.OrderBy(m => m.Ad).ToList();
            int index = -1;
            if (kod != null) index = cmbMehsul.Items.Cast<Mehsul>().ToList().FindIndex(m => m.Kod == kod);
            if (index >= 0) cmbMehsul.SelectedIndex = index;
            yuklenir = false;
            if (index < 0) QiymetiYenile();
            MeblegHesabla();
        }

        void QiymetiYenile()
        {
            Mehsul m = cmbMehsul.SelectedItem as Mehsul;
            if (m == null) return;
            decimal q = rbMedaxil.Checked ? m.AlisQiymeti : m.SatisQiymeti;
            numHQiymet.Value = Math.Min(q, numHQiymet.Maximum);
        }

        void MeblegHesabla()
        {
            Mehsul m = cmbMehsul.SelectedItem as Mehsul;
            if (m == null)
            {
                lblStok.Text = "";
                lblMebleg.Text = "0.00 AZN";
                return;
            }
            lblStok.Text = "Anbarda: " + m.Miqdar + " " + m.Vahid + "   |   Alış: " + m.AlisQiymeti.ToString("0.00") + "   Satış: " + m.SatisQiymeti.ToString("0.00") + " AZN";
            lblMebleg.Text = (numHQiymet.Value * numHMiqdar.Value).ToString("N2") + " AZN";
        }

        void HereketGoster()
        {
            string a = txtHAxtar.Text.Trim();
            string nov = cmbFiltrNov.SelectedIndex > 0 ? cmbFiltrNov.Text : "";
            List<Hereket> siyahi = hereketler
                .Where(h => a == "" || Icerir(h.MehsulAd, a) || Icerir(h.Qeyd, a))
                .Where(h => nov == "" || h.Novu == nov)
                .OrderByDescending(h => h.Tarix)
                .ToList();

            dgvHereket.DataSource = null;
            dgvHereket.DataSource = siyahi;
            dgvHereket.Columns["Tarix"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvHereket.Columns["Tarix"].FillWeight = 120;
            dgvHereket.Columns["MehsulAd"].FillWeight = 180;
            dgvHereket.Columns["Qiymet"].DefaultCellStyle.Format = "N2";
            dgvHereket.Columns["Mebleg"].DefaultCellStyle.Format = "N2";
            dgvHereket.ClearSelection();

            lblH1Deyer.Text = hereketler.Where(h => h.Novu == "Mədaxil").Sum(h => h.Mebleg).ToString("N2") + " AZN";
            lblH2Deyer.Text = hereketler.Where(h => h.Novu == "Məxaric").Sum(h => h.Mebleg).ToString("N2") + " AZN";
            lblH3Deyer.Text = hereketler.Count.ToString();
        }

        void Saxla()
        {
            File.WriteAllLines(mehsulFayl, mehsullar.Select(m =>
                m.Kod + "|" + m.Ad + "|" + m.Kateqoriya + "|" + m.Vahid + "|" + m.Yer + "|" + m.Miqdar + "|" + m.Minimum + "|" +
                m.AlisQiymeti.ToString(ci) + "|" + m.SatisQiymeti.ToString(ci) + "|" + m.Techizatci + "|" + m.Qeyd), Encoding.UTF8);
            File.WriteAllLines(hereketFayl, hereketler.Select(h =>
                h.Tarix.ToString("yyyy-MM-dd HH:mm:ss", ci) + "|" + h.MehsulAd + "|" + h.Novu + "|" + h.Miqdar + "|" +
                h.Qiymet.ToString(ci) + "|" + h.Mebleg.ToString(ci) + "|" + h.Qaliq + "|" + h.Qeyd), Encoding.UTF8);
        }

        void Yukle()
        {
            if (File.Exists(mehsulFayl))
            {
                foreach (string s in File.ReadAllLines(mehsulFayl, Encoding.UTF8))
                {
                    string[] h = s.Split('|');
                    if (h.Length < 11) continue;
                    try
                    {
                        mehsullar.Add(new Mehsul
                        {
                            Kod = h[0],
                            Ad = h[1],
                            Kateqoriya = h[2],
                            Vahid = h[3],
                            Yer = h[4],
                            Miqdar = int.Parse(h[5]),
                            Minimum = int.Parse(h[6]),
                            AlisQiymeti = decimal.Parse(h[7], ci),
                            SatisQiymeti = decimal.Parse(h[8], ci),
                            Techizatci = h[9],
                            Qeyd = h[10]
                        });
                    }
                    catch (FormatException)
                    {
                    }
                }
            }
            else
            {
                Numune("PRD-0001", "Samsung Galaxy A54", "Elektronika", "ədəd", "A-01", 25, 10, 520m, 640m, "Samsung Azərbaycan");
                Numune("PRD-0002", "Logitech klaviatura K120", "Elektronika", "ədəd", "A-03", 8, 10, 28m, 39m, "Baku Electronics");
                Numune("PRD-0003", "Düyü Basmati", "Ərzaq", "kq", "B-02", 300, 50, 2.4m, 3.2m, "Aqro Plus");
                Numune("PRD-0004", "Günəbaxan yağı 5 L", "Ərzaq", "ədəd", "B-04", 0, 20, 11.5m, 14m, "Aqro Plus");
                Numune("PRD-0005", "Kişi köynəyi", "Geyim", "ədəd", "C-05", 60, 15, 14m, 25m, "Moda Tekstil");
                Numune("PRD-0006", "A4 kağız (500 vərəq)", "Kanselyariya", "qutu", "D-01", 40, 20, 6.8m, 9.5m, "Ofis Dünyası");
                Numune("PRD-0007", "Tozsoran Bosch", "Məişət", "ədəd", "E-02", 12, 5, 180m, 249m, "Bosch Servis");
                Numune("PRD-0008", "Əl yuyan maye", "Məişət", "litr", "E-07", 15, 20, 1.9m, 3.5m, "Təmiz Ev");
                Saxla();
            }

            if (File.Exists(hereketFayl))
            {
                foreach (string s in File.ReadAllLines(hereketFayl, Encoding.UTF8))
                {
                    string[] h = s.Split('|');
                    if (h.Length < 8) continue;
                    try
                    {
                        hereketler.Add(new Hereket
                        {
                            Tarix = DateTime.ParseExact(h[0], "yyyy-MM-dd HH:mm:ss", ci),
                            MehsulAd = h[1],
                            Novu = h[2],
                            Miqdar = int.Parse(h[3]),
                            Qiymet = decimal.Parse(h[4], ci),
                            Mebleg = decimal.Parse(h[5], ci),
                            Qaliq = int.Parse(h[6]),
                            Qeyd = h[7]
                        });
                    }
                    catch (FormatException)
                    {
                    }
                }
            }
        }

        void Numune(string kod, string ad, string kat, string vahid, string yer, int miqdar, int min, decimal alis, decimal satis, string techizatci)
        {
            mehsullar.Add(new Mehsul
            {
                Kod = kod,
                Ad = ad,
                Kateqoriya = kat,
                Vahid = vahid,
                Yer = yer,
                Miqdar = miqdar,
                Minimum = min,
                AlisQiymeti = alis,
                SatisQiymeti = satis,
                Techizatci = techizatci,
                Qeyd = ""
            });
        }
    }
}
