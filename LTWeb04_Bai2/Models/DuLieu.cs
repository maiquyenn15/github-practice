using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LTWeb04_Bai2.Models
{
    public class DuLieu
    {
        static string strcon = "Data Source=DESKTOP-6AVRF6E;database=QL_NhanSu; User ID=uyen; Password=123 ;Integrated Security=True";
        SqlConnection con = new SqlConnection(strcon);

        public List<Employee> dsNV = new List<Employee>();
        public List<Department> dsPhongBan = new List<Department>();


        public DuLieu()
        {
            ThietLap_DSNV();
        }

        public void ThietLap_DSNV()
        { 
            SqlDataAdapter da = new SqlDataAdapter("select * from tblEmployee", con);
            DataTable dt = new DataTable();
      
            da.Fill(dt);
            foreach (System.Data.DataRow r in dt.Rows)
            {
                Employee nv = new Employee();
                nv.MaNV = int.Parse(r["MaNV"].ToString());
                nv.TenNV = r["Ten"].ToString();
                nv.GioiTinh = r["GioiTinh"].ToString();
                nv.Tinh = r["Tinh"].ToString();
                nv.Mapg = (int) r["DepId"];
                dsNV.Add(nv);
            }
        }

        public void ThietLap_DSPhongBan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Department", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow r in dt.Rows)
            {
                var pb = new Department();
                pb.MaPG = int.Parse(r["DepId"].ToString());
                pb.TenPG = r["Name"].ToString();
                dsPhongBan.Add(pb);
            }
        }
        public Department ChiTietPhongBan(int id)
        {
            Department department = new Department();
            string sqlScript = String.Format("select * from Department where DepId={0}",id);
            SqlDataAdapter da = new SqlDataAdapter(sqlScript, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            department.MaPG = int.Parse(dt.Rows[0]["DepId"].ToString());
            department.TenPG = dt.Rows[0]["DepName"].ToString();
            return department;
        }

        public List<Employee> DanhSachNhanVienTheoMaPhong(int id)
        {
            List<Employee> ds = new List<Employee>();
            string sqlScript = "select * from tblEmployee where DepId=@id";
            SqlDataAdapter da = new SqlDataAdapter(sqlScript, con);
            da.SelectCommand.Parameters.AddWithValue("@id", id);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow r in dt.Rows)
            {
                Employee nv = new Employee();
                nv.MaNV = int.Parse(r["MaNV"].ToString());
                nv.TenNV = r["Ten"].ToString();
                nv.GioiTinh = r["GioiTinh"].ToString();
                nv.Tinh = r["Tinh"].ToString();
                nv.Mapg = (int)r["DepId"];
                ds.Add(nv);
            }
            return ds;
        }
    }
}