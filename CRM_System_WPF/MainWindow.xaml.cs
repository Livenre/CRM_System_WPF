using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace CRM_System_WPF
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Client> Clients { get; set; } = new ObservableCollection<Client>();

        public SystemUser CurrentUser { get; set; }

        private readonly string _dataPath = "../../../crm_clients.json";

        public MainWindow()
        {
            InitializeComponent();

            CurrentUser = new SystemUser { Username = "Admin_Kirill", Role = UserRole.Admin };
            //CurrentUser = new SystemUser { Username = "Manager_Kirill", Role = UserRole.Manager };

            LoadData();

            ClientsDataGrid.ItemsSource = Clients;
        }

        private void SaveData()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string jsonString = JsonSerializer.Serialize(Clients, options);
                File.WriteAllText(_dataPath, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні даних: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_dataPath))
                {
                    string jsonString = File.ReadAllText(_dataPath);

                    if (!string.IsNullOrWhiteSpace(jsonString))
                    {
                        var loadedClients = JsonSerializer.Deserialize<ObservableCollection<Client>>(jsonString);

                        if (loadedClients != null)
                        {
                            Clients = loadedClients;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при завантаженні даних: {ex.Message}\nСтворено нову порожню базу.", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Clients = new ObservableCollection<Client>();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveData();
            base.OnClosing(e);
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var newClient = new Client
            {
                FullName = "Новий клієнт",
                LastContactDate = DateTime.Now,
                BirthDate = DateTime.Now
            };
            Clients.Add(newClient);
            ClientsDataGrid.SelectedItem = newClient;
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client selectedClient)
            {
                if (CurrentUser.Role != UserRole.Admin)
                {
                    MessageBox.Show("Тільки адміністратор може видаляти клієнтів!", "Помилка доступу", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Clients.Remove(selectedClient);
            }
        }

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client selectedClient)
            {
                string newCommentText = NewCommentTextBox.Text;

                if (string.IsNullOrWhiteSpace(newCommentText)) return;

                string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                string safeUsername = CurrentUser.Username ?? "Невідомий";

                string formattedComment = $"[{timestamp} {CurrentUser.Role} {safeUsername}]: {newCommentText}\n";

                selectedClient.Comments += formattedComment;
                selectedClient.LastContactDate = DateTime.Now;

                NewCommentTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Спочатку оберіть клієнта зі списку.", "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}