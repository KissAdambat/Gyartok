using Egyuttesek;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace Gyartok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            exitbtn.Click += (s, e) => Close();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadGyartokAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadGyartokAsync()
        {
            var table = await Task.Run(() =>
            {
                const string sql = "SELECT * FROM gyartok";
                var dt = new DataTable();

                using (var reader = Connect.ExecuteReader(sql))
                {
                    dt.Load(reader);
                }

                return dt;
            });

            datagrid.ItemsSource = table.DefaultView;
        }
        private async void dbbtn_Click(object sender, RoutedEventArgs e)
        {
            if (datagrid.SelectedItem == null)
            {
                MessageBox.Show("Válassz ki egy gyártót a táblázatból.",
                    "Info",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var drv = datagrid.SelectedItem as System.Data.DataRowView;

            if (drv == null)
            {
                MessageBox.Show("A kiválasztott sor nem értelmezhető.",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            string gyarto = drv["gyarto"].ToString();

            try
            {
                int db = await System.Threading.Tasks.Task.Run(() =>
                {
                    const string sql = @"
                SELECT COUNT(*)
                FROM szerszamok
                WHERE gyarto = @gyarto";

                    using (var reader = Connect.ExecuteReader(
                        sql,
                        new MySqlConnector.MySqlParameter("@gyarto", gyarto)))
                    {
                        if (reader.Read())
                        {
                            return Convert.ToInt32(reader.GetValue(0));
                        }
                    }

                    return 0;
                });

                MessageBox.Show(
                    $"A(z) {gyarto} gyártóhoz tartozó szerszámok száma: {db}",
                    "Szerszámok száma",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Hiba a lekérdezés során: {ex.Message}",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async void leanyvbtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = await System.Threading.Tasks.Task.Run(() =>
                {
                    const string sql = "SELECT * FROM gyartok ORDER BY (leanyvallalatok+0) DESC LIMIT 1";
                    using (var reader = Connect.ExecuteReader(sql))
                    {
                        if (!reader.Read())
                            return (System.Collections.Generic.Dictionary<string, object>)null;

                        var dict = new System.Collections.Generic.Dictionary<string, object>(System.StringComparer.OrdinalIgnoreCase);
                        for (int i = 0; i < reader.FieldCount; i++)
                            dict[reader.GetName(i)] = reader.GetValue(i);
                        return dict;
                    }
                });

                if (row == null)
                {
                    MessageBox.Show("Nem találtunk gyártókat.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string GetFirst(System.Collections.Generic.Dictionary<string, object> d, params string[] keys)
                {
                    foreach (var k in keys)
                    {
                        if (d.TryGetValue(k, out var v) && v != DBNull.Value)
                            return v?.ToString();
                    }
                    return null;
                }

                var name = GetFirst(row, "gyarto") ?? "<unknown title>";
                var rav = GetFirst(row, "nemzetiseg") ?? "<unknown artist>";
                var darab = GetFirst(row, "leanyvallalatok") ?? "<unknown length>";

                MessageBox.Show($"Legtöbb leányvállalat: {darab}\n By: {name}\n Székhelye: {rav}", "Longest album", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
