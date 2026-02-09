using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace OrszagokApp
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
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string[] sorok = File.ReadAllLines(openFileDialog.FileName);
                    orszagok.Clear();
                    lbAdatok.Items.Clear();
                    for (int i = 0; i < sorok.Length; i += 3)
                    {
                        if (i + 2 < sorok.Length)
                        {
                            var o = new Orszag
                            {
                                Nev = sorok[i],
                                Nepesseg = double.Parse(sorok[i + 1]),
                                Kontinens = sorok[i + 2]
                            };
                            orszagok.Add(o);
                            lbAdatok.Items.Add(o);
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hiba: " + ex.Message); }
            }
        }

        private void BtnMegszamol_Click(object sender, RoutedEventArgs e)
        {
            if (!orszagok.Any()) return;
            int db = rbTobb.IsChecked == true ?
                orszagok.Count(o => o.Nepesseg > 10000) :
                orszagok.Count(o => o.Nepesseg <= 10000);
            txtDarab.Text = db.ToString();
        }

        private void BtnKiiratas_Click(object sender, RoutedEventArgs e)
        {
            if (!orszagok.Any()) return;
            var keresett = cbMinMax.SelectedIndex == 0 ?
                orszagok.OrderByDescending(o => o.Nepesseg).First() :
                orszagok.OrderBy(o => o.Nepesseg).First();
            MessageBox.Show($"{keresett.Nev}: {keresett.Nepesseg} ezer fő");
        }

        private void BtnAtlag_Click(object sender, RoutedEventArgs e)
        {
            if (!orszagok.Any()) return;
            MessageBox.Show($"Átlag: {orszagok.Average(o => o.Nepesseg):F2} ezer fő");
        }

        private void MenuEuropaiak_Click(object sender, RoutedEventArgs e)
        {
            var euLista = orszagok.Where(o => o.Kontinens.ToLower().Contains("európa")).ToList();
            EuropaiakWindow euAblak = new EuropaiakWindow(euLista);
            euAblak.ShowDialog();
        }

        private void BtnKilepes_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}