using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb04_Bai2.Models
{
    public class Employee
    {

        public int MaNV { get; set; }   
        public string TenNV { get; set; }
        public string GioiTinh { get; set; }
        public string Tinh { get; set; }

        public int Mapg { get; set; }
    }
}