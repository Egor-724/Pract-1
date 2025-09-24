
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LibMas;
using Lib_7;
namespace Практическая_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int[] mas;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btn_Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btn_inf_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Анисимов Егор ИСП-21\nВвести n целых чисел.\nДля чисел < 0 вычислить x^2.\nРезультат вывести на экран.");
        }

        private void btnFull_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbDiapozon.Text, out int randmax) || randmax <= 0)
            {
                MessageBox.Show("Введите корректное положительное число для диапазона.");
                return;
            }
            if (!int.TryParse(tbColumnCount.Text, out int Count) || Count <= 0)
            {
                MessageBox.Show("Введите корректное положительное число для количества элементов.");
                return;
            }

            mas = new int[Count];
            ArrayManager.Fill(mas, randmax);
            DataGrid.ItemsSource = mas.ToDataTable().DefaultView;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbColumnCount.Text, out int Count) || Count <= 0)
            {
                MessageBox.Show("Введите корректное количество элементов.");
                return;
            }

            mas = new int[Count];
            DataGrid.ItemsSource = mas.ToDataTable().DefaultView;
        }

        private void btn_Clearrez_Click_1(object sender, RoutedEventArgs e)
        {
            tb_rez.Clear();
        }
        private void editor_Datagrid(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            mas[indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);
        }

        private void tbcalc_Click(object sender, RoutedEventArgs e)
        {
            if (mas == null || mas.Length == 0)
            {
                MessageBox.Show("Массив пуст.");
                return;
            }

            int[] result = Calculator.ProcessArray(mas);

           
            tb_rez.Text = "";
            for (int i = 0; i < result.Length; i++)
            {
                tb_rez.Text += result[i].ToString() + Environment.NewLine;
            }
        }

        private void miCleanAll_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            mas = null;
            tbColumnCount.Clear();
            tbDiapozon.Clear();
            tb_rez.Clear();
        }

        private void miCleanLB_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            mas = null;
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            if (mas != null)
                ArrayManager.SaveToFile(mas);
            else
                MessageBox.Show("Массив пуст.");
        }

        private void btn_open_Click(object sender, RoutedEventArgs e)
        {
            mas = ArrayManager.LoadFromFile();
            if (mas != null)
                DataGrid.ItemsSource = mas.ToDataTable().DefaultView;
        }
       
    }
}
    

