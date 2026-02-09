using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace OrszagokApp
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
            var sorok = euAdatok.Select(o => $"{o.Nev};{o.Nepesseg};{o.Kontinens}");
            File.WriteAllLines("Europaiak.txt", sorok);
            MessageBox.Show("Mentve az Europaiak.txt fájlba!");
        }
    }
}