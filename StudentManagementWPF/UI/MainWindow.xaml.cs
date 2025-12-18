using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StudentManagementWPF.Models;

namespace StudentManagementWPF
{
    public partial class MainWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();
        private List<Student> studentList;
        private List<Class> classList;

        public MainWindow()
        {
            InitializeComponent();
            LoadClassList();
            LoadGender();
            LoadStudents();
        }

        private void LoadGender()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add(new ComboBoxItem { Content = "Male" });
            cmbGender.Items.Add(new ComboBoxItem { Content = "Female" });
        }

        private void LoadClassList()
        {
            classList = db.GetClasses();
            cmbClass.ItemsSource = classList;
            cmbClass.DisplayMemberPath = "ClassName";
            cmbClass.SelectedValuePath = "Id";

            cmbFilterClass.ItemsSource = classList;
            cmbFilterClass.DisplayMemberPath = "ClassName";
            cmbFilterClass.SelectedValuePath = "Id";
        }

        private void LoadStudents()
        {
            studentList = db.GetStudents();

            // map ClassId → ClassName
            foreach (var s in studentList)
            {
                var cls = classList.FirstOrDefault(c => c.Id == s.ClassId);
                s.ClassName = cls != null ? cls.ClassName : "";
            }

            dgStudents.ItemsSource = studentList;
        }

        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            Student s = new Student
            {
                FullName = txtFullName.Text.Trim(),
                Gender = ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString(),
                BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now,
                ClassId = (int)cmbClass.SelectedValue,
                Address = txtAddress.Text.Trim()
            };

            db.AddStudent(s);
            MessageBox.Show("Thêm sinh viên thành công!");
            ClearForm();
            LoadStudents();
        }

        private void BtnUpdateStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null) { MessageBox.Show("Chọn sinh viên cần sửa!"); return; }
            if (!ValidateForm()) return;

            Student s = (Student)dgStudents.SelectedItem;
            s.FullName = txtFullName.Text.Trim();
            s.Gender = ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString();
            s.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now;
            s.ClassId = (int)cmbClass.SelectedValue;
            s.Address = txtAddress.Text.Trim();

            db.UpdateStudent(s);
            MessageBox.Show("Cập nhật sinh viên thành công!");
            ClearForm();
            LoadStudents();
        }

        private void BtnDeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem == null) { MessageBox.Show("Chọn sinh viên cần xóa!"); return; }

            Student s = (Student)dgStudents.SelectedItem;
            var result = MessageBox.Show($"Bạn có chắc muốn xóa {s.FullName}?", "Xác nhận", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                db.DeleteStudent(s.Id);
                MessageBox.Show("Xóa thành công!");
                ClearForm();
                LoadStudents();
            }
        }

        private void BtnClearForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            cmbGender.SelectedIndex = -1;
            dpBirthDate.SelectedDate = null;
            cmbClass.SelectedIndex = -1;
            txtAddress.Clear();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Nhập họ tên!"); return false; }
            if (cmbGender.SelectedIndex == -1) { MessageBox.Show("Chọn giới tính!"); return false; }
            if (dpBirthDate.SelectedDate == null) { MessageBox.Show("Chọn ngày sinh!"); return false; }
            if (cmbClass.SelectedIndex == -1) { MessageBox.Show("Chọn lớp!"); return false; }
            if (string.IsNullOrWhiteSpace(txtAddress.Text)) { MessageBox.Show("Nhập địa chỉ!"); return false; }
            return true;
        }

        private void dgStudents_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgStudents.SelectedItem == null) return;

            Student s = (Student)dgStudents.SelectedItem;
            txtFullName.Text = s.FullName;
            cmbGender.SelectedItem = cmbGender.Items.Cast<ComboBoxItem>()
                                   .FirstOrDefault(i => i.Content.ToString() == s.Gender);
            dpBirthDate.SelectedDate = s.BirthDate;
            cmbClass.SelectedValue = s.ClassId;
            txtAddress.Text = s.Address;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string key = txtSearch.Text.Trim().ToLower();
            dgStudents.ItemsSource = studentList
                .Where(s => s.FullName.ToLower().Contains(key) || s.Address.ToLower().Contains(key))
                .ToList();
        }
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (studentList == null) return;

            var filtered = studentList.AsEnumerable();

            if (cmbFilterGender.SelectedItem != null &&
                ((ComboBoxItem)cmbFilterGender.SelectedItem).Content.ToString() != "All")
            {
                string gender = ((ComboBoxItem)cmbFilterGender.SelectedItem).Content.ToString();
                filtered = filtered.Where(s => s.Gender == gender);
            }

            if (cmbFilterClass.SelectedValue != null)
            {
                int classId = (int)cmbFilterClass.SelectedValue;
                filtered = filtered.Where(s => s.ClassId == classId);
            }

            dgStudents.ItemsSource = filtered.ToList();
        }


        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            cmbFilterGender.SelectedIndex = 0;
            cmbFilterClass.SelectedIndex = -1;
            dgStudents.ItemsSource = studentList;
        }
    }
}
