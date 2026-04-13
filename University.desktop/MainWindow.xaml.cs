using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using University.decktop.Models;

namespace University.decktop
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClientHandler handler = new HttpClientHandler()
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };

        private readonly HttpClient _client = new HttpClient(handler);
        private const string ApiUrl = "http://localhost:5029/api/students"; 

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void LoadData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var students = await _client.GetFromJsonAsync<List<Student>>(ApiUrl);
                StudentsGrid.ItemsSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}