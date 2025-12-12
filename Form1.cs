using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bttuan5
{
    public partial class Form1 : Form
    {
        private StudentContextDB db = new StudentContextDB();
        private int selectedIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadKhoa();
            LoadSinhVien();
        }

        private void LoadKhoa()
        {
            if (!db.Faculties.Any())
            {
                db.Faculties.Add(new Faculty { FacultyID = 1, FacultyName = "Công Nghệ Thông Tin" });
                db.Faculties.Add(new Faculty { FacultyID = 2, FacultyName = "Kinh Tế" });
                db.Faculties.Add(new Faculty { FacultyID = 3, FacultyName = "Ngoại Ngữ" });
                db.SaveChanges();
            }
            
            cmbKhoa.DataSource = db.Faculties.ToList();
            cmbKhoa.DisplayMember = "FacultyName";
            cmbKhoa.ValueMember = "FacultyID";
        }

        private void LoadSinhVien()
        {
            RefreshDataGridView();
        }

        private void RefreshDataGridView()
        {
            var displayData = db.Students.Select(sv => new
            {
                MSSV = sv.StudentID,
                HoTen = sv.FullName,
                Khoa = sv.Faculty.FacultyName,
                DiemTB = sv.AverageScore
            }).ToList();
            
            dgvSinhVien.DataSource = displayData;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            
            if (db.Students.Any(sv => sv.StudentID == txtMSSV.Text))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            var student = new Student
            {
                StudentID = txtMSSV.Text,
                FullName = txtHoTen.Text,
                FacultyID = (int)cmbKhoa.SelectedValue,
                AverageScore = float.Parse(txtDiemTB.Text)
            };
            
            db.Students.Add(student);
            db.SaveChanges();
            RefreshDataGridView();
            MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!ValidateInput()) return;
            
            var student = db.Students.FirstOrDefault(s => s.StudentID == txtMSSV.Text);
            if (student != null)
            {
                student.FullName = txtHoTen.Text;
                student.FacultyID = (int)cmbKhoa.SelectedValue;
                student.AverageScore = float.Parse(txtDiemTB.Text);
                
                db.SaveChanges();
                RefreshDataGridView();
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var student = db.Students.FirstOrDefault(s => s.StudentID == txtMSSV.Text);
                if (student != null)
                {
                    db.Students.Remove(student);
                    db.SaveChanges();
                    RefreshDataGridView();
                    MessageBox.Show("Xóa dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetForm();
                }
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                var studentId = row.Cells["MSSV"].Value?.ToString();
                
                if (!string.IsNullOrEmpty(studentId))
                {
                    var student = db.Students.FirstOrDefault(s => s.StudentID == studentId);
                    if (student != null)
                    {
                        txtMSSV.Text = student.StudentID;
                        txtHoTen.Text = student.FullName;
                        cmbKhoa.SelectedValue = student.FacultyID;
                        txtDiemTB.Text = student.AverageScore.ToString();
                    }
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            if (txtMSSV.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            if (!float.TryParse(txtDiemTB.Text, out float diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm trung bình không hợp lệ (0-10)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            return true;
        }

        private void ResetForm()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cmbKhoa.SelectedIndex = 0;
            selectedIndex = -1;
        }


    }
    

}
