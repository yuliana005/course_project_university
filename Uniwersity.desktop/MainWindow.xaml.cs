using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using Uniwersity.desktop.Models; // Проверь, чтобы путь совпадал с папкой Models

namespace Uniwersity.desktop
{
    public partial class MainWindow : Window
    {
        // Тот самый обработчик для игнорирования SSL
        private static readonly HttpClientHandler _handler = new HttpClientHandler()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };

        private readonly HttpClient _client = new HttpClient(_handler);
        
        // ОБНОВЛЕННЫЙ ПОРТ ИЗ ТВОЕЙ ОШИБКИ
        private const string ApiUrl = "http://localhost:5029/api/students"; 

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void LoadStudents_Click(object sender, RoutedEventArgs e)
        {
            try 
            {
                // Если API на http, а не https, проверь это в браузере!
                var students = await _client.GetFromJsonAsync<List<Student>>(ApiUrl);
                StudentsGrid.ItemsSource = students;
            }
            catch (Exception ex)
            {
                // Выводим подробную ошибку, если что-то пойдет не так
                MessageBox.Show($"Детали ошибки: {ex.Message}");
            }
        }
    }
}