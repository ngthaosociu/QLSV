using QLSV.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    public partial class frmFaculty : Form
    {
        public frmFaculty()
        {
            InitializeComponent();
            //Lấy dữ liệu từ bảng Faculty
            StudentContextDB faculty = new StudentContextDB();
            List<Faculty> listfaculties = faculty.Faculty.ToList();
            fillDvFaculty(listfaculties);
        }

        private void fillDvFaculty(List<Faculty> listfaculties)
        {
            dgvKhoa.Rows.Clear();
            foreach (Faculty faculty in listfaculties)
            {
                int indexRow = dgvKhoa.Rows.Add();
                dgvKhoa.Rows[indexRow].Cells[0].Value = faculty.FacultyID;
                dgvKhoa.Rows[indexRow].Cells[1].Value = faculty.FacultyName;
                dgvKhoa.Rows[indexRow].Cells[2].Value = faculty.TotalProfessor;
            }
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            //Thêm hoặc sửa khoa
            StudentContextDB faculty = new StudentContextDB();
            Faculty newFaculty = new Faculty();
            newFaculty.FacultyID = int.Parse(txtMaKhoa.Text);
            newFaculty.FacultyName = txtTenKhoa.Text;
            newFaculty.TotalProfessor = int.Parse(txtTongGS.Text);
            faculty.Faculty.Add(newFaculty);
            faculty.SaveChanges();
            List<Faculty> listfaculties = faculty.Faculty.ToList();
            fillDvFaculty(listfaculties);
            MessageBox.Show("Thêm khoa thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            //Xóa khoa
            StudentContextDB faculty = new StudentContextDB();
            int facultyID = int.Parse(txtMaKhoa.Text);
            Faculty deleteFaculty = faculty.Faculty.Where(f => f.FacultyID == facultyID).FirstOrDefault();
            if (deleteFaculty != null)
            {
                faculty.Faculty.Remove(deleteFaculty);
                faculty.SaveChanges();
                List<Faculty> listfaculties = faculty.Faculty.ToList();
                fillDvFaculty(listfaculties);
                MessageBox.Show("Xóa khoa thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy khoa với Mã Khoa đã nhập.");
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            //Dong form
            this.Close();
        }

        private void dgvKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
