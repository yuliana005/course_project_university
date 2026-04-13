namespace University.Desktop.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string GroupName { get; set; } // Получаем через JOIN в API
        public string Address { get; set; }
        public string Phone { get; set; }
    }
}