using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LTWeb04_Bai2.Models;

namespace LTWeb04_Bai2.ViewModels
{
    public class DepartmentViewModel
    {
        public Department Department { get; set; }
        public List<Employee> Employees { get; set; }
    }
}