using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Studentt.models;

namespace Studentt
{
    public partial class Form1 : Form
    {
        private Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
            bindingSource1.DataSource = new List<Student>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var students = db.Students.ToList();
                
                // Tạo danh sách StudentViewModel với STT liên tiếp
                var studentViewModels = students.Select((s, index) => new StudentViewModel
                {
                    STT = index + 1,
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Age = s.Age,
                    Major = s.Major
                }).ToList();
                
                bindingSource1.DataSource = studentViewModels;
                dataGridViewStudents.DataSource = bindingSource1;
                bindingNavigator1.BindingSource = bindingSource1;
                
                // Đặt tên cột nếu có dữ liệu
                if (dataGridViewStudents.Columns.Count >= 5)
                {
                    dataGridViewStudents.Columns[0].HeaderText = "STT";
                    dataGridViewStudents.Columns[1].HeaderText = "Mã SV";
                    dataGridViewStudents.Columns[2].HeaderText = "Tên Sinh Viên";
                    dataGridViewStudents.Columns[3].HeaderText = "Tuổi";
                    dataGridViewStudents.Columns[4].HeaderText = "Ngành Học";
                    
                    // Ẩn cột Mã SV nếu không cần thiết
                    dataGridViewStudents.Columns[1].Visible = false;
                    
                    dataGridViewStudents.Columns[0].Width = 40;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void ClearInputFields()
        {
            textBoxFullName.Clear();
            textBoxAge.Clear();
            comboBoxMajor.SelectedIndex = -1;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sinh viên!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxAge.Text) || !int.TryParse(textBoxAge.Text, out int age))
            {
                MessageBox.Show("Vui lòng nhập tuổi hợp lệ!");
                return false;
            }

            if (comboBoxMajor.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn ngành học!");
                return false;
            }

            return true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                Student newStudent = new Student
                {
                    FullName = textBoxFullName.Text,
                    Age = int.Parse(textBoxAge.Text),
                    Major = comboBoxMajor.SelectedItem.ToString()
                };

                db.Students.Add(newStudent);
                db.SaveChanges();

                MessageBox.Show("Thêm sinh viên thành công!");
                
                // Refresh dữ liệu
                LoadData();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sinh viên: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            try
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", 
                    "Xác nhận xóa", MessageBoxButtons.YesNo);
                
                if (result == DialogResult.Yes)
                {
                    StudentViewModel viewModel = bindingSource1.Current as StudentViewModel;
                    if (viewModel != null)
                    {
                        var student = db.Students.Find(viewModel.StudentId);
                        if (student != null)
                        {
                            db.Students.Remove(student);
                            db.SaveChanges();
                            MessageBox.Show("Xóa sinh viên thành công!");
                            
                            // Refresh dữ liệu
                            LoadData();
                            ClearInputFields();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sinh viên: " + ex.Message);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                StudentViewModel viewModel = bindingSource1.Current as StudentViewModel;
                if (viewModel != null)
                {
                    var existingStudent = db.Students.Find(viewModel.StudentId);
                    if (existingStudent != null)
                    {
                        existingStudent.FullName = textBoxFullName.Text;
                        existingStudent.Age = int.Parse(textBoxAge.Text);
                        existingStudent.Major = comboBoxMajor.SelectedItem.ToString();

                        db.SaveChanges();
                        MessageBox.Show("Sửa sinh viên thành công!");
                        
                        // Refresh dữ liệu
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sinh viên: " + ex.Message);
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Count == 0)
            {
                MessageBox.Show("Danh sách sinh viên trống!");
                return;
            }

            if (bindingSource1.Position < bindingSource1.Count - 1)
            {
                bindingSource1.Position++;
            }
            else
            {
                MessageBox.Show("Đã đến sinh viên cuối cùng!");
            }
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Count == 0)
            {
                MessageBox.Show("Danh sách sinh viên trống!");
                return;
            }

            if (bindingSource1.Position > 0)
            {
                bindingSource1.Position--;
            }
            else
            {
                MessageBox.Show("Đã đến sinh viên đầu tiên!");
            }
        }

        private void dataGridViewStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                bindingSource1.Position = e.RowIndex;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Form1_Load(this, e);
        }
    }
}
