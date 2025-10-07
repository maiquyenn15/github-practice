using LTWeb04_Bai2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb04_Bai2.ViewModels;
namespace LTWeb04_Bai2.Controllers
{
    public class HomeController : Controller
    { DuLieu csdl = new DuLieu();
        public ActionResult HienThiNhanvien()
        {
            List<Employee> ds = csdl.dsNV;
            return View(ds);
        }

        public ActionResult HienThiPhongBan()
        {
            List<Department> ds = csdl.dsPhongBan;

            return View(ds);
        }

        public ActionResult Detail_PhongBan(int id)
        {
            DepartmentViewModel department = new DepartmentViewModel();
            Department ds=csdl.ChiTietPhongBan(id);
            List<Employee> nv = csdl.DanhSachNhanVienTheoMaPhong(id);
            department.Department = ds;

            department.Employees = nv;

            return View(department);
        }
    }
}