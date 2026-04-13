using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Npgsql;
using University.Models.Entities;
using System.Windows.Input;

namespace University.DesktopDB;

public partial class MainWindow : Window
{
    private readonly string _connectionString;

    public MainWindow()
    {
        InitializeComponent();

        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        _connectionString = config.GetConnectionString("DefaultConnection") 
                           ?? throw new Exception("Error");
        
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            var students = new List<Student>();
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            using var command = new NpgsqlCommand("SELECT * FROM public.get_all_students()", connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = Convert.ToInt32(reader["student_id"]),
                    GroupId = Convert.ToInt32(reader["group_id"]),
                    FullName = reader["full_name"]?.ToString() ?? "",
                    Address = reader["address"]?.ToString() ?? "",
                    Telephone = reader["telephone"]?.ToString() ?? "",
                    BirthDate = reader["birth_date"] != DBNull.Value 
                        ? reader.GetDateTime(reader.GetOrdinal("birth_date")) 
                        : null,
                    GroupName = reader["name_group"]?.ToString() ?? ""
                });
            }
            StudentsGrid.ItemsSource = students;
            StatusText.Text = $"Count: {students.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private void ToggleAddPanel_Click(object sender, RoutedEventArgs e)
    {
        AddStudentPanel.Visibility = AddStudentPanel.Visibility == Visibility.Visible 
            ? Visibility.Collapsed 
            : Visibility.Visible;
    }
    private void ConfirmAdd_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(AddFullName.Text) || string.IsNullOrWhiteSpace(AddGroupNameInput.Text))
            {
                MessageBox.Show("Заполните ФИО и название группы");
                return;
            }

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT public.add_student_by_group_name(@p_gname, @p_fname, @p_addr, @p_tel, @p_birth)", conn);
    
            cmd.Parameters.AddWithValue("p_gname", AddGroupNameInput.Text.Trim());
            cmd.Parameters.AddWithValue("p_fname", AddFullName.Text);
            cmd.Parameters.AddWithValue("p_addr", AddAddress.Text);
            cmd.Parameters.AddWithValue("p_tel", AddPhone.Text);

            var birthParam = new NpgsqlParameter("p_birth", NpgsqlTypes.NpgsqlDbType.Date);
            birthParam.Value = (object?)AddBirthDate.SelectedDate ?? DBNull.Value;
            cmd.Parameters.Add(birthParam);

            cmd.ExecuteScalar();

            AddFullName.Clear();
            AddGroupNameInput.Clear();
            AddPhone.Clear();
            AddAddress.Clear();
            AddBirthDate.SelectedDate = null;
            AddStudentPanel.Visibility = Visibility.Collapsed;
            LoadData();
            StatusText.Text = "Студент добавлен";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private void LoadStudents_Click(object sender, RoutedEventArgs e) => LoadData();

    private void SearchStudent_Click(object sender, RoutedEventArgs e)
    {
        string searchName = SearchNameInput.Text.Trim();
        if (string.IsNullOrEmpty(searchName)) 
        {
            MessageBox.Show("Введите ФИО для поиска");
            return;
        }

        try
        {
            var students = new List<Student>();
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT * FROM get_students_by_fullname(@p_name)", conn);
            cmd.Parameters.AddWithValue("p_name", searchName);
    
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(reader.GetOrdinal("student_id")),
                    GroupId = reader.GetInt32(reader.GetOrdinal("group_id")),
                    FullName = reader["full_name"]?.ToString() ?? "",
                    Address = reader["address"]?.ToString() ?? "",
                    Telephone = reader["telephone"]?.ToString() ?? "",
                    BirthDate = reader["birth_date"] != DBNull.Value 
                        ? reader.GetDateTime(reader.GetOrdinal("birth_date")) 
                        : null,
                    GroupName = reader["name_group"]?.ToString() ?? "" 
                });
            }

            StudentsGrid.ItemsSource = null;
            StudentsGrid.ItemsSource = students;
        
            if (students.Count == 0)
            {
                MessageBox.Show("Студенты не найдены");
                LoadData(); 
            }
        
            StatusText.Text = $"Найдено: {students.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка поиска: " + ex.Message);
        }
    }
    private void EditStudent_Click(object sender, RoutedEventArgs e)
    {
        var selected = StudentsGrid.SelectedItem as Student;
        if (selected == null)
        {
            MessageBox.Show("Выберите студента из списка");
            return;
        }
    
        EditStudentPanel.Visibility = Visibility.Visible;
        
        EditStudentId.Text = selected.StudentId.ToString();
        EditFullName.Text = selected.FullName;
        
        EditGroupNameInput.Text = selected.GroupName; 
    
        EditPhone.Text = selected.Telephone;
        EditAddress.Text = selected.Address;
        EditBirthDate.SelectedDate = selected.BirthDate;
    }
    private void SearchGroup_Click(object sender, RoutedEventArgs e)
    {
        // Теперь берем текст напрямую
        string searchName = SearchGroupIdInput.Text.Trim(); 
    
        if (string.IsNullOrEmpty(searchName))
        {
            MessageBox.Show("Введите название группы для поиска");
            return;
        }

        try
        {
            var groups = new List<StudentGroup>();
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
    
            // Вызываем новую функцию поиска по имени
            using var cmd = new NpgsqlCommand("SELECT * FROM public.get_group_by_name(@name)", conn);
            cmd.Parameters.AddWithValue("name", searchName);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                groups.Add(new StudentGroup
                {
                    GroupId = Convert.ToInt32(reader["group_id"]),
                    NameGroup = reader["name_group"]?.ToString() ?? "",
                    Speciality = reader["speciality"]?.ToString() ?? "",
                    CodeSpeciality = reader["code_speciality"]?.ToString() ?? "",
                    Course = Convert.ToInt32(reader["course"])
                });
            }

            if (groups.Count > 0)
            {
                GroupsGrid.ItemsSource = groups;
                StatusText.Text = $"Найдено групп: {groups.Count}";
            }
            else
            {
                MessageBox.Show("Группа с таким названием не найдена");
                LoadGroups_Click(null!, null!); 
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка поиска: " + ex.Message);
        }
    }
    
    private void ConfirmEdit_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(EditStudentId.Text, out int id)) return;
            if (string.IsNullOrWhiteSpace(EditGroupNameInput.Text)) return;

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT public.update_student_by_group_name(@id, @gname, @name, @addr, @tel, @birth)", conn);
    
            cmd.Parameters.AddWithValue("id", id);
            cmd.Parameters.AddWithValue("gname", EditGroupNameInput.Text.Trim());
            cmd.Parameters.AddWithValue("name", EditFullName.Text);
            cmd.Parameters.AddWithValue("addr", EditAddress.Text);
            cmd.Parameters.AddWithValue("tel", EditPhone.Text);

            var birthParam = new NpgsqlParameter("birth", NpgsqlTypes.NpgsqlDbType.Date);
            birthParam.Value = (object?)EditBirthDate.SelectedDate ?? DBNull.Value;
            cmd.Parameters.Add(birthParam);

            cmd.ExecuteScalar();

            EditStudentPanel.Visibility = Visibility.Collapsed;
            LoadData(); 
            StatusText.Text = "Данные обновлены";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private void CloseEdit_Click(object sender, RoutedEventArgs e)
    {
        EditStudentPanel.Visibility = Visibility.Collapsed;
    }
    private void DeleteStudent_Click(object sender, RoutedEventArgs e)
    {
        var selected = StudentsGrid.SelectedItem as Student;
        if (selected == null)
        {
            MessageBox.Show("Сначала выберите студента в списке!");
            return;
        }

        var result = MessageBox.Show(
            $"Вы уверены, что хотите удалить студента: {selected.FullName}?", 
            "Подтверждение удаления", 
            MessageBoxButton.YesNo, 
            MessageBoxImage.Warning);
        
        if (result == MessageBoxResult.Yes)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT public.delete_student(@id)", conn);
                cmd.Parameters.AddWithValue("id", selected.StudentId);
            
                cmd.ExecuteNonQuery();
                
                LoadStudents_Click(null!, null!);
                StatusText.Text = $"Студент {selected.FullName} успешно удален";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }
    }
    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (NavStudents.IsChecked == true) {
            MainTabControl.SelectedIndex = 0;
            LoadStudents_Click(null!, null!); 
        }
        else if (NavGroups.IsChecked == true) {
            MainTabControl.SelectedIndex = 1;
            LoadGroups_Click(null!, null!); 
        }
        else if (NavDisciplines.IsChecked == true) {
            MainTabControl.SelectedIndex = 2; 
            LoadDisciplines_Click(null!, null!);
        }
        else if (NavStudyPlan.IsChecked == true) {
            MainTabControl.SelectedIndex = 3; 
            LoadStudyPlans_Click(null!, null!);
        }
        else if (NavProgress.IsChecked == true)
        {
            MainTabControl.SelectedIndex = 4;
            LoadProgress_Click(null!, null!);
        }
        else if (NavReports.IsChecked == true)
        {
            MainTabControl.SelectedIndex = 5;
            LoadProgress_Click(null!, null!);
        }
    }

private void LoadGroups_Click(object sender, RoutedEventArgs e)
{
    try {
        var groups = new List<StudentGroup>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_groups()", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) {
            groups.Add(new StudentGroup {
                GroupId = Convert.ToInt32(reader["group_id"]),
                NameGroup = reader["name_group"].ToString()!,
                Speciality = reader["speciality"].ToString()!,
                CodeSpeciality = reader["code_speciality"].ToString()!,
                Course = Convert.ToInt32(reader["course"])
            });
        }
        GroupsGrid.ItemsSource = groups;
        StatusText.Text = "Группы обновлены";
    } catch (Exception ex) { MessageBox.Show(ex.Message); }
}

private void ToggleAddGroupPanel_Click(object sender, RoutedEventArgs e) => 
    AddGroupPanel.Visibility = AddGroupPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;

private void ConfirmAddGroup_Click(object sender, RoutedEventArgs e)
{
    try {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT public.add_group(@n, @s, @c, @cr)", conn);
        cmd.Parameters.AddWithValue("n", AddGroupName.Text);
        cmd.Parameters.AddWithValue("s", AddSpec.Text);
        cmd.Parameters.AddWithValue("c", AddCode.Text);
        cmd.Parameters.AddWithValue("cr", int.Parse(AddCourse.Text));
        cmd.ExecuteNonQuery();
        AddGroupPanel.Visibility = Visibility.Collapsed;
        LoadGroups_Click(null!, null!);
    } catch (Exception ex) { MessageBox.Show(ex.Message); }
}

private void EditGroup_Click(object sender, RoutedEventArgs e)
{
    var s = GroupsGrid.SelectedItem as StudentGroup;
    if (s == null) return;
    EditGroupPanel.Visibility = Visibility.Visible;
    EditGroupIdVal.Text = s.GroupId.ToString();
    EditGroupName.Text = s.NameGroup;
    EditSpec.Text = s.Speciality;
    EditCode.Text = s.CodeSpeciality;
    EditCourse.Text = s.Course.ToString();
}

private void ConfirmEditGroup_Click(object sender, RoutedEventArgs e)
{
    try {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT public.update_group(@id, @n, @s, @c, @cr)", conn);
        cmd.Parameters.AddWithValue("id", int.Parse(EditGroupIdVal.Text));
        cmd.Parameters.AddWithValue("n", EditGroupName.Text);
        cmd.Parameters.AddWithValue("s", EditSpec.Text);
        cmd.Parameters.AddWithValue("c", EditCode.Text);
        cmd.Parameters.AddWithValue("cr", int.Parse(EditCourse.Text));
        cmd.ExecuteNonQuery();
        EditGroupPanel.Visibility = Visibility.Collapsed;
        LoadGroups_Click(null, null);
    } catch (Exception ex) { MessageBox.Show(ex.Message); }
}

private void DeleteGroup_Click(object sender, RoutedEventArgs e)
{
    var s = GroupsGrid.SelectedItem as StudentGroup;
    if (s == null) return;
    if (MessageBox.Show("Удалить группу?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes) {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT public.delete_group(@id)", conn);
        cmd.Parameters.AddWithValue("id", s.GroupId);
        cmd.ExecuteNonQuery();
        LoadGroups_Click(null!, null!);
    }
}

private void LoadDisciplines_Click(object sender, RoutedEventArgs e)
{
    try 
    {
        var items = new List<Discipline>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_disciplines()", conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read()) 
        {
            items.Add(new Discipline 
            {
                DisciplineId = Convert.ToInt32(reader["out_id"]),
                NameDiscipline = reader["out_name"]?.ToString() ?? ""
            });
        }
        
        DisciplinesGrid.ItemsSource = items;
        StatusText.Text = $"Загружено: {items.Count}";
    } 
    catch (Exception ex) 
    { 
        MessageBox.Show("Ошибка при чтении из базы: " + ex.Message); 
    }
}
private void SearchDiscipline_Click(object sender, RoutedEventArgs e)
{
    string searchName = SearchDisciplineNameInput.Text.Trim();
    if (string.IsNullOrEmpty(searchName))
    {
        MessageBox.Show("Введите название дисциплины для поиска");
        return;
    }

    try
    {
        var items = new List<Discipline>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_discipline_by_name(@name)", conn);
        cmd.Parameters.AddWithValue("name", $"%{searchName}%"); 

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new Discipline
            {
                
                DisciplineId = Convert.ToInt32(reader[0]),
                NameDiscipline = reader[1]?.ToString() ?? ""
            });
        }

        DisciplinesGrid.ItemsSource = items;
        StatusText.Text = $"Найдено: {items.Count}";

        if (items.Count == 0)
        {
            MessageBox.Show("Дисциплина не найдена");
            LoadDisciplines_Click(null!, null!);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка поиска: " + ex.Message);
    }
}
private void ToggleAddDiscipline_Click(object sender, RoutedEventArgs e) 
{
    
    EditDisciplineId.Text = "0"; 
    EditDisciplineName.Clear();
    
    DisciplineEditPanel.Visibility = Visibility.Visible;
    DisciplinePanelTitle.Text = "ДОБАВЛЕНИЕ НОВОЙ ДИСЦИПЛИНЫ";
}

private void EditDiscipline_Click(object sender, RoutedEventArgs e)
{
    var selected = DisciplinesGrid.SelectedItem as Discipline;
    if (selected == null)
    {
        MessageBox.Show("Выберите дисциплину в таблице!");
        return;
    }

    DisciplineEditPanel.Visibility = Visibility.Visible;
    DisciplinePanelTitle.Text = "РЕДАКТИРОВАНИЕ ДИСЦИПЛИНЫ";
    
    EditDisciplineId.Text = selected.DisciplineId.ToString();
    EditDisciplineName.Text = selected.NameDiscipline;
}

private void ConfirmDisciplineSave_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (string.IsNullOrWhiteSpace(EditDisciplineName.Text)) return;

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        bool isUpdate = int.TryParse(EditDisciplineId.Text, out int id) && id > 0;

        string sql = isUpdate 
            ? "SELECT public.update_discipline(@id, @name)" 
            : "SELECT public.add_discipline(@name)";

        using var cmd = new NpgsqlCommand(sql, conn);
        
        if (isUpdate)
        {
            cmd.Parameters.AddWithValue("id", id);
        }
        cmd.Parameters.AddWithValue("name", EditDisciplineName.Text.Trim());

        cmd.ExecuteScalar();

        DisciplineEditPanel.Visibility = Visibility.Collapsed;
        EditDisciplineId.Text = "0"; 
        LoadDisciplines_Click(null!, null!);
        
        StatusText.Text = isUpdate ? "Дисциплина обновлена" : "Дисциплина добавлена";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка сохранения: " + ex.Message);
    }
}

private void DeleteDiscipline_Click(object sender, RoutedEventArgs e) 
{
    var selected = DisciplinesGrid.SelectedItem as Discipline;
    if (selected == null) return;
    if (MessageBox.Show("Удалить дисциплину?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes) {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT public.delete_discipline(@id)", conn);
        cmd.Parameters.AddWithValue("id", selected.DisciplineId);
        cmd.ExecuteScalar();
        LoadDisciplines_Click(null!, null!);
    }
}
private void LoadStudyPlans_Click(object sender, RoutedEventArgs e)
{
    try
    {
        var items = new List<StudyPlan>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_study_plans()", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new StudyPlan
            {
                GroupName = reader[0]?.ToString() ?? "",      
                DisciplineName = reader[1]?.ToString() ?? "", 
                Course = Convert.ToInt32(reader[2]),          
                Semester = Convert.ToInt32(reader[3]),        
                ControlType = reader[4]?.ToString() ?? ""     
            });
        }

        StudyPlansGrid.ItemsSource = items;
        StatusText.Text = "Учебный план обновлен";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка: " + ex.Message);
    }
}
private void SearchPlan_Click(object sender, RoutedEventArgs e)
{
    string searchText = SearchPlanGroupInput.Text.Trim();
    if (string.IsNullOrEmpty(searchText))
    {
        LoadStudyPlans_Click(null!, null!); 
        return;
    }

    try
    {
        var items = new List<StudyPlan>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM public.search_study_plan(@p_name)", conn);
        cmd.Parameters.AddWithValue("p_name", searchText);
        
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new StudyPlan
            {
                GroupName = reader[0]?.ToString() ?? "",
                DisciplineName = reader[1]?.ToString() ?? "",
                Course = Convert.ToInt32(reader[2]),
                Semester = Convert.ToInt32(reader[3]),
                ControlType = reader[4]?.ToString() ?? ""
            });
        }

        StudyPlansGrid.ItemsSource = items;
        StatusText.Text = $"Найдено записей для '{searchText}': {items.Count}";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка поиска: " + ex.Message);
    }
}
private void ToggleAddPlan_Click(object sender, RoutedEventArgs e)
{
    AddPlanPanel.Visibility = AddPlanPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
}

// Сохранение
private void ConfirmAddPlan_Click(object sender, RoutedEventArgs e)
{
    try
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT public.add_study_plan_by_names(@g, @d, @c, @s, @ctrl)", conn);
        
        cmd.Parameters.AddWithValue("g", PlanGroupNameInput.Text.Trim());
        cmd.Parameters.AddWithValue("d", PlanDiscNameInput.Text.Trim());
        cmd.Parameters.AddWithValue("c", int.Parse(PlanCourseInput.Text));
        cmd.Parameters.AddWithValue("s", int.Parse(PlanSemesterInput.Text));
        cmd.Parameters.AddWithValue("ctrl", PlanControlInput.Text.Trim());

        cmd.ExecuteScalar();

        MessageBox.Show("Дисциплина добавлена в план!");
        AddPlanPanel.Visibility = Visibility.Collapsed;
        LoadStudyPlans_Click(null!, null!); 
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка: " + ex.Message);
    }
}
// 1. Открытие панели и заполнение данными
private void EditPlan_Click(object sender, RoutedEventArgs e)
{
    if (StudyPlansGrid.SelectedItem is StudyPlan selected)
    {
        EditPlanGroup.Text = selected.GroupName;
        EditPlanDisc.Text = selected.DisciplineName;
        EditPlanCourse.Text = selected.Course.ToString();
        EditPlanSemester.Text = selected.Semester.ToString();
        EditPlanControl.Text = selected.ControlType;
        
        // Запоминаем старый семестр, т.к. он часть ключа
        OldSemesterVal.Text = selected.Semester.ToString();

        AddPlanPanel.Visibility = Visibility.Collapsed;
        EditPlanPanel.Visibility = Visibility.Visible;
    }
    else
    {
        MessageBox.Show("Выберите запись в таблице!");
    }
}

// 2. Подтверждение изменений
private void ConfirmEditPlan_Click(object sender, RoutedEventArgs e)
{
    try
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT public.update_study_plan_by_names(@oldG, @oldD, @oldS, @newC, @newS, @newCtrl)", conn);
        
        cmd.Parameters.AddWithValue("oldG", EditPlanGroup.Text);
        cmd.Parameters.AddWithValue("oldD", EditPlanDisc.Text);
        cmd.Parameters.AddWithValue("oldS", int.Parse(OldSemesterVal.Text)); // Ищем по старому
        
        cmd.Parameters.AddWithValue("newC", int.Parse(EditPlanCourse.Text)); // Обновляем на новый
        cmd.Parameters.AddWithValue("newS", int.Parse(EditPlanSemester.Text));
        cmd.Parameters.AddWithValue("newCtrl", EditPlanControl.Text);

        cmd.ExecuteScalar();

        EditPlanPanel.Visibility = Visibility.Collapsed;
        LoadStudyPlans_Click(null!, null!);
        StatusText.Text = "Запись успешно обновлена";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка при обновлении: " + ex.Message);
    }
}
private void DeletePlan_Click(object sender, RoutedEventArgs e)
{
    if (StudyPlansGrid.SelectedItem is StudyPlan selected)
    {
        var result = MessageBox.Show(
            $"Вы уверены, что хотите удалить из плана:\nГруппа: {selected.GroupName}\nПредмет: {selected.DisciplineName}\nСеместр: {selected.Semester}?", 
            "Подтверждение удаления", 
            MessageBoxButton.YesNo, 
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                conn.Open();

                using var cmd = new NpgsqlCommand("SELECT public.delete_study_plan_by_names(@g, @d, @s)", conn);
                
                cmd.Parameters.AddWithValue("g", selected.GroupName);
                cmd.Parameters.AddWithValue("d", selected.DisciplineName);
                cmd.Parameters.AddWithValue("s", selected.Semester);

                cmd.ExecuteScalar();
                
                LoadStudyPlans_Click(null!, null!);
                StatusText.Text = "Запись удалена из учебного плана";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }
    }
    else
    {
        MessageBox.Show("Выберите запись в таблице для удаления!");
    }
}
private void LoadProgress_Click(object sender, RoutedEventArgs e)
{
    try
    {
        var items = new List<Progress>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_all_progress()", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new Progress
            {
                // Заполняем имена для DataGrid
                StudentName = reader[0]?.ToString() ?? "",
                DisciplineName = reader[1]?.ToString() ?? "",
                // Заполняем остальные данные
                Semester = Convert.ToInt32(reader[2]),
                Grade = reader[3]?.ToString(),
                ControlType = reader[4]?.ToString() ?? "",
                Status = reader[5]?.ToString()
            });
        }

        ProgressGrid.ItemsSource = items;
        StatusText.Text = $"Успеваемость загружена: {items.Count} строк";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка загрузки: " + ex.Message);
    }
}
private void ToggleAddProgress_Click(object sender, RoutedEventArgs e)
{
    AddProgressPanel.Visibility = AddProgressPanel.Visibility == Visibility.Visible 
        ? Visibility.Collapsed : Visibility.Visible;
}

private void SearchProgress_Click(object sender, RoutedEventArgs e)
{
    string searchName = SearchProgressInput.Text.Trim();
    
    if (string.IsNullOrEmpty(searchName))
    {
        LoadProgress_Click(null!, null!);
        return;
    }

    try
    {
        var items = new List<Progress>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        using var cmd = new NpgsqlCommand("SELECT * FROM public.search_progress_by_student(@p_name)", conn);
        cmd.Parameters.AddWithValue("p_name", searchName);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new Progress
            {
                StudentName = reader[0]?.ToString() ?? "",
                DisciplineName = reader[1]?.ToString() ?? "",
                Semester = Convert.ToInt32(reader[2]),
                Grade = reader[3]?.ToString(),
                ControlType = reader[4]?.ToString() ?? "",
                Status = reader[5]?.ToString()
            });
        }

        ProgressGrid.ItemsSource = items;
        StatusText.Text = $"Найдено записей для '{searchName}': {items.Count}";
        
        if (items.Count == 0)
        {
            MessageBox.Show("Записи об успеваемости данного студента не найдены.");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка поиска: " + ex.Message);
    }
}

private void ConfirmAddProgress_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (string.IsNullOrWhiteSpace(ProgressStudentInput.Text) || string.IsNullOrWhiteSpace(ProgressDiscInput.Text))
        {
            MessageBox.Show("Введите ФИО студента и название дисциплины!");
            return;
        }
        
        if (!int.TryParse(ProgressSemInput.Text, out int semester))
        {
            MessageBox.Show("Семестр должен быть целым числом!");
            return;
        }

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        using var cmd = new NpgsqlCommand("SELECT public.add_progress_by_names(@s, @d, @sem, @g, @ctrl, @stat)", conn);
        
        cmd.Parameters.AddWithValue("s", ProgressStudentInput.Text.Trim());
        cmd.Parameters.AddWithValue("d", ProgressDiscInput.Text.Trim());
        cmd.Parameters.AddWithValue("sem", semester);
        cmd.Parameters.AddWithValue("g", ProgressGradeInput.Text ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("ctrl", "Экзамен"); 
        cmd.Parameters.AddWithValue("stat", ProgressStatusInput.Text ?? (object)DBNull.Value);

        cmd.ExecuteScalar();
        
        MessageBox.Show("Данные успешно сохранены/обновлены!");
        
        ProgressStudentInput.Clear();
        ProgressDiscInput.Clear();
        ProgressGradeInput.Clear();
        
        AddProgressPanel.Visibility = Visibility.Collapsed;
        LoadProgress_Click(null!, null!); 
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка: " + ex.Message);
    }
}
// 1. Подготовка данных (когда нажали кнопку Изменить над таблицей)
private void EditProgress_Click(object sender, RoutedEventArgs e)
{
    if (ProgressGrid.SelectedItem is Progress selected)
    {
        EditProgStudent.Text = selected.StudentName;
        EditProgDisc.Text = selected.DisciplineName;
        EditProgSem.Text = selected.Semester.ToString();
        EditProgGrade.Text = selected.Grade;
        EditProgStatus.Text = selected.Status;

        AddProgressPanel.Visibility = Visibility.Collapsed;
        EditProgressPanel.Visibility = Visibility.Visible;
    }
    else
    {
        MessageBox.Show("Сначала выберите строку в таблице!");
    }
}

private void ConfirmEditProgress_Click(object sender, RoutedEventArgs e)
{
    try
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        
        using var cmd = new NpgsqlCommand("SELECT public.add_progress_by_names(@s, @d, @sem, @g, @ctrl, @stat)", conn);
        
        cmd.Parameters.AddWithValue("s", EditProgStudent.Text);
        cmd.Parameters.AddWithValue("d", EditProgDisc.Text);
        cmd.Parameters.AddWithValue("sem", int.Parse(EditProgSem.Text));
        cmd.Parameters.AddWithValue("g", EditProgGrade.Text ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("ctrl", "Экзамен"); 
        cmd.Parameters.AddWithValue("stat", EditProgStatus.Text ?? (object)DBNull.Value);

        cmd.ExecuteScalar();

        EditProgressPanel.Visibility = Visibility.Collapsed;
        LoadProgress_Click(null!, null!);
        StatusText.Text = "Данные успеваемости обновлены";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка обновления: " + ex.Message);
    }
}
private void DeleteProgress_Click(object sender, RoutedEventArgs e)
{
    if (ProgressGrid.SelectedItem is Progress selected)
    {
        var result = MessageBox.Show(
            $"Вы уверены, что хотите удалить оценку студента {selected.StudentName} по дисциплине {selected.DisciplineName} (семестр {selected.Semester})?", 
            "Подтверждение", 
            MessageBoxButton.YesNo, 
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                conn.Open();

                using var cmd = new NpgsqlCommand("SELECT public.delete_progress_by_names(@s, @d, @sem)", conn);
                cmd.Parameters.AddWithValue("s", selected.StudentName);
                cmd.Parameters.AddWithValue("d", selected.DisciplineName);
                cmd.Parameters.AddWithValue("sem", selected.Semester);

                cmd.ExecuteScalar();

                StatusText.Text = "Запись удалена";
                LoadProgress_Click(null!, null!); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }
    }
    else
    {
        MessageBox.Show("Выберите запись для удаления!");
    }
}
private void LoadReport(int reportId, string title)
{
    try
    {
        var data = new List<Progress>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM public.get_progress_report(@p_type)", conn);
        cmd.Parameters.AddWithValue("p_type", reportId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            data.Add(new Progress {
                StudentName = reader[0]?.ToString() ?? "",
                DisciplineName = reader[1]?.ToString() ?? "",
                Semester = Convert.ToInt32(reader[2]),
                Grade = reader[3]?.ToString(),
                Status = reader[5]?.ToString()
            });
        }

        ReportsGrid.ItemsSource = data;
        StatusText.Text = $"Сформирован отчет: {title} ({data.Count} зап.)";
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка: " + ex.Message);
    }
}

private void ShowExcellent_Click(object sender, RoutedEventArgs e) => LoadReport(1, "Отличники");
private void ShowGood_Click(object sender, RoutedEventArgs e) => LoadReport(2, "Хорошисты");
private void ShowFailed_Click(object sender, RoutedEventArgs e) => LoadReport(3, "Должники");
private void CloseDisciplineEdit_Click(object sender, RoutedEventArgs e) => 
    DisciplineEditPanel.Visibility = Visibility.Collapsed;
}
