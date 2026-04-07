using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace FiltrologiyaWPF
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Request> requests;
        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();
            requests = new ObservableCollection<Request>();
            dgRequests.ItemsSource = requests;

            
        }

        // Добавление заявки
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Заполните ФИО и телефон!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Request newRequest = new Request
            {
                Id = nextId++,
                ClientName = txtClientName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                FilterType = (cmbFilterType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Механический"
            };

            requests.Add(newRequest);

            // Очистка формы
            txtClientName.Clear();
            txtPhone.Clear();
            cmbFilterType.SelectedIndex = 0;

            MessageBox.Show("Заявка успешно добавлена!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Отметка о выполнении
        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Request request = btn.Tag as Request;

            if (request != null && !request.IsCompleted)
            {
                request.IsCompleted = true;
                RefreshDataGrid();
            }
        }

        // Удаление заявки
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Request request = btn.Tag as Request;

            if (request != null)
            {
                if (MessageBox.Show($"Удалить заявку №{request.Id} от {request.ClientName}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    requests.Remove(request);
                }
            }
        }

        // Обновление таблицы
        private void RefreshDataGrid()
        {
            var temp = requests.ToList();
            requests.Clear();
            foreach (var item in temp)
                requests.Add(item);
        }
    }
}