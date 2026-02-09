using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace ZelenakSz_13.A_orszagokszk
{
    public partial class MainWindow : Window
    {
        List<Orszag> orszagok = new List<Orszag>();

        public MainWindow()
        {
            InitializeComponent();
            cbMinMax.Items.Add("legnagyobb");
            cbMinMax.Items.Add("legkisebb");
            cbMinMax.SelectedIndex = 0;
        }

        private void MenuBetoltes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = "Orszagok.txt";
            if (File.Exists(fajlNev))
            {
                try
                {
                    string[] sorok = File.ReadAllLines(fajlNev);
                    orszagok.Clear();
                    lbAdatok.Items.Clear();
                    for (int i = 0; i < sorok.Length; i += 3)
                    {
                        if (i + 2 < sorok.Length)
                        {
                            orszagok.Add(new Orszag
                            {
                                Nev = sorok[i],
                                Nepesseg = double.Parse(sorok[i + 1]),
                                Kontinens = sorok[i + 2]
                            });
                            lbAdatok.Items.Add(orszagok.Last());
                        }
                    }
                    MessageBox.Show("Sikeres betöltés!");
                }
                catch (Exception ex) { MessageBox.Show("Hiba: " + ex.Message); }
            }
            else { MessageBox.Show("A fájl (Orszagok.txt) nem található!"); }
        }

        private void BtnMegszamol_Click(object sender, RoutedEventArgs e)
        {
            if (orszagok.Count == 0) return;
            // 10 millió fő = 10000 ezer fő
            int db = rbTobb.IsChecked == true ?
                orszagok.Count(o => o.Nepesseg > 10000) :
                orszagok.Count(o => o.Nepesseg <= 10000);
            txtDarab.Text = db.ToString();
        }

        private void BtnKiiratas_Click(object sender, RoutedEventArgs e)
        {
            if (orszagok.Count == 0) return;
            var eredmeny = cbMinMax.SelectedIndex == 0 ?
                orszagok.OrderByDescending(o => o.Nepesseg).First() :
                orszagok.OrderBy(o => o.Nepesseg).First();
            MessageBox.Show($"{eredmeny.Nev}: {eredmeny.Nepesseg} ezer fő");
        }

        private void BtnAtlag_Click(object sender, RoutedEventArgs e)
        {
            if (orszagok.Count == 0) return;
            MessageBox.Show($"Átlagos népesség: {orszagok.Average(o => o.Nepesseg):F2} ezer fő");
        }

        private void MenuEuropaiak_Click(object sender, RoutedEventArgs e)
        {
            var euLista = orszagok.Where(o => o.Kontinens.Equals("Európa", StringComparison.OrdinalIgnoreCase)).ToList();
            EuropaiakWindow euAblak = new EuropaiakWindow(euLista);
            euAblak.ShowDialog();
        }

        private void BtnKilepes_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}