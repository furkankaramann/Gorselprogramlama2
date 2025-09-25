using System;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Üst sayaç
        int üstSaat = 20, üstDakika = 33, üstSaniye = 50, üstSalise = 0;

        // Alt sayaç
        int SistemSaat = 0, SistemDakika = 0, SistemSaniye = 0, SistemSalise = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!timer1.Enabled && (SistemSaat != 0 || SistemDakika != 0 || SistemSaniye != 0 || SistemSalise != 0))
            {
                // Üst sayaç durdu, alt sayaç başlat
                timer2.Start();
                button1.Enabled = false; // alt sayaç çalışırken butonu devre dışı bırak
            }
            else
            {
                // Üst sayaç başlat
                timer1.Start();
                button1.Enabled = false;

                // Alt sayaç için Türkiye saatini al
                DateTime now = DateTime.Now;
                SistemSaat = now.Hour;
                SistemDakika = now.Minute;
                SistemSaniye = now.Second;
                SistemSalise = now.Millisecond / 10;

                AltSaat.Text = SistemSaat.ToString();
                AltDakika.Text = SistemDakika.ToString();
                AltSaniye.Text = SistemSaniye.ToString();
                AltSalise.Text = SistemSalise.ToString();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ÜstSalise.Text = üstSalise.ToString();
            ÜstSaniye.Text = üstSaniye.ToString();
            ÜstDakika.Text = üstDakika.ToString();
            ÜstSaat.Text = üstSaat.ToString();

            üstSalise++;
            if (üstSalise == 100)
            {
                üstSalise = 0;
                üstSaniye++;
            }
            if (üstSaniye == 60)
            {
                üstSaniye = 0;
                üstDakika++;
            }
            if (üstDakika == 60)
            {
                üstDakika = 0;
                üstSaat++;
            }

            // Türkiye saatine gelince dur
            if (üstSalise == SistemSalise && üstSaniye == SistemSaniye &&
                üstDakika == SistemDakika && üstSaat == SistemSaat)
            {
                timer1.Stop();
                button1.Enabled = true; // tekrar başlatmak için aktif et
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (SistemSalise > 0)
            {
                SistemSalise--;
            }
            else
            {
                if (SistemSaniye > 0) { SistemSaniye--; SistemSalise = 99; }
                else
                {
                    if (SistemDakika > 0) { SistemDakika--; SistemSaniye = 59; SistemSalise = 99; }
                    else
                    {
                        if (SistemSaat > 0) { SistemSaat--; SistemDakika = 59; SistemSaniye = 59; SistemSalise = 99; }
                        else
                        {
                            timer2.Stop();
                            MessageBox.Show("Tebrikler Sayaç Tamamlandı!");
                            Application.Exit();
                        }
                    }
                }
            }

            AltSalise.Text = SistemSalise.ToString();
            AltSaniye.Text = SistemSaniye.ToString();
            AltDakika.Text = SistemDakika.ToString();
            AltSaat.Text = SistemSaat.ToString();
        }
    }
}
