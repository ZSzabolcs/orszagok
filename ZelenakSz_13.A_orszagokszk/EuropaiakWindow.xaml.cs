using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace ZelenakSz_13.A_orszagokszk
{
    public partial class EuropaiakWindow : Window
    {
        List<Orszag> euAdatok;
        public EuropaiakWindow(List<Orszag> lista)
        {
            InitializeComponent();
            euAdatok = lista;
            lbEu.ItemsSource = euAdatok;
        }

        private void MenuMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var sorok = euAdatok.Select(o => $"{o.Nev};{o.Nepesseg};{o.Kontinens}");
                File.WriteAllLines("Europaiak.txt", sorok);
                MessageBox.Show("Lista mentve az Europaiak.txt fájlba!");
            }
            catch (IOException ex)
            {
                MessageBox.Show("Hiba a mentésnél: " + ex.Message);
            }
        }
    }
}