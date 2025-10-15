using QLSV.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StudentContextDB student = new StudentContextDB();
            List<Student> liststudents = student.Student.ToList();
            List<Faculty> listfaculties = student.Faculty.ToList();
            fillCbbKhoa(listfaculties);
            fillDvStudents(liststudents);
        }
        private void fillDvStudents(List<Student> liststudents)
        {
            dgvSinhvien.Rows.Clear();

            foreach (Student student in liststudents)
            {
                int indexRow = dgvSinhvien.Rows.Add();
                dgvSinhvien.Rows[indexRow].Cells[0].Value = student.StudentID;
                dgvSinhvien.Rows[indexRow].Cells[1].Value = student.FullName;
                dgvSinhvien.Rows[indexRow].Cells[2].Value = student.AvgScore;
                dgvSinhvien.Rows[indexRow].Cells[3].Value = student.Faculty.FacultyName;
                dgvSinhvien.Rows[indexRow].Cells[4].Value = student.Gioitinh;
            }
        }
        private void fillCbbKhoa(List<Faculty> listfaculties)
        {
            cbbKhoa.DataSource = listfaculties;
            cbbKhoa.DisplayMember = "FacultyName";
            cbbKhoa.ValueMember = "FacultyID";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            StudentContextDB student = new StudentContextDB();
            Student newStudent = new Student();
            newStudent.StudentID = txtMSSV.Text;
            newStudent.FullName = txtHoten.Text;
            newStudent.AvgScore = double.Parse(txtDTB.Text);
            newStudent.FacultyID = (int)cbbKhoa.SelectedValue;
            if (rdoNam.Checked)
            {
                newStudent.Gioitinh = "Nam";
            }
            else
            {
                newStudent.Gioitinh = "Nữ";
            }
            student.Student.Add(newStudent);
            student.SaveChanges();
            List<Student> liststudents = student.Student.ToList();
            fillDvStudents(liststudents);
            MessageBox.Show("Thêm sinh viên thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            StudentContextDB student = new StudentContextDB();
            string studentID = txtMSSV.Text;
            Student editStudent = student.Student.Where(s => s.StudentID == studentID).FirstOrDefault();
            if (editStudent != null)
            {
                editStudent.FullName = txtHoten.Text;
                editStudent.AvgScore = double.Parse(txtDTB.Text);
                editStudent.FacultyID = (int)cbbKhoa.SelectedValue;
                if (rdoNam.Checked)
                {
                    editStudent.Gioitinh = "Nam";
                }
                else
                {
                    editStudent.Gioitinh = "Nữ";
                }
                student.SaveChanges();
                List<Student> liststudents = student.Student.ToList();
                fillDvStudents(liststudents);
                MessageBox.Show("Sửa sinh viên thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên với MSSV đã nhập.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            StudentContextDB student = new StudentContextDB();
            string studentID = txtMSSV.Text;
            Student deleteStudent = student.Student.Where(s => s.StudentID == studentID).FirstOrDefault();
            if (deleteStudent != null)
            {
                student.Student.Remove(deleteStudent);
                student.SaveChanges();
                List<Student> liststudents = student.Student.ToList();
                fillDvStudents(liststudents);
                MessageBox.Show("Xóa sinh viên thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên với MSSV đã nhập.");
            }
        }
        private void dgvSinhvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //hiển thị thông tin sinh viên lên các textbox khi click vào datagrinview
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhvien.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells[0].Value.ToString();
                txtHoten.Text = row.Cells[1].Value.ToString();
                txtDTB.Text = row.Cells[2].Value.ToString();
                cbbKhoa.Text = row.Cells[3].Value.ToString();
                if (row.Cells[4].Value.ToString() == "Nam")
                {
                    rdoNam.Checked = true;
                }
                else
                {
                    rdoNu.Checked = true;
                }
            }
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            frmFaculty frm = new frmFaculty();
            frm.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            //Thoát
            this.Close();
        }
    }
}
