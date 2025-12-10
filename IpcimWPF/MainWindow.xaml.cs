using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace IpcimWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            csudh.Program.AdatBeolvasas();
            dtg_Domains.ItemsSource = csudh.Program.domains;
        }

        private void Button_Add_Click(object sender, RoutedEventArgs e)
        {
            string domain = txt_Domain.Text.Trim();
            string ipAddress = txt_IpAddress.Text.Trim();

            if (!string.IsNullOrEmpty(domain) && !string.IsNullOrEmpty(ipAddress))
            {
                csudh.Program.domains.Add(new csudh.Domain { DomainName = domain, IpAddress = ipAddress });
                dtg_Domains.Items.Refresh();
                txt_Domain.Clear();
                txt_IpAddress.Clear();
            }
            else
            {
                MessageBox.Show("Mindkét mezőt ki kell tölteni!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "domainek.txt");
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (var item in csudh.Program.domains)
                    {
                        writer.WriteLine($"{item.DomainName};{item.IpAddress}");
                    }
                }
                MessageBox.Show("Sikeres Mentés !", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class DomainItem
    {
        public string DomainName { get; set; }
        public string IpAddress { get; set; }
    }
}
