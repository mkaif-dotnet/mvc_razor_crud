using mvc_razor_insert.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace mvc_razor_insert.Controllers
{
    public class EmployeeController : Controller
    {
        DatabaseContext _db = new DatabaseContext();

        [HttpGet]
        public ActionResult AddUser(int B = 0)
        {
            ViewBag.dpt = _db.tbldepartments.ToList();
            ViewBag.crs = _db.tblcourses.ToList();
            ViewBag.BT = "Save";
            tblemployee _emp = new tblemployee();
            if (B > 0)
            {
                var data = (from U in _db.tblemployees where U.Empid == B select U).ToList();
                _emp.Empid = data[0].Empid;
                _emp.Name = data[0].Name;
                _emp.Salary = data[0].Salary;
                _emp.Age = data[0].Age;
                ViewBag.BT = "Update";
            }

            return View(_emp);
        }
        [HttpPost]
        public ActionResult AddUser(tblemployee _usr)
        {
            if (_usr.Empid > 0)
            {
                _db.Entry(_usr).State = System.Data.Entity.EntityState.Modified;

            }
            else
            {
                _db.tblemployees.Add(_usr);
            }

            _db.SaveChanges();
            return RedirectToAction("ShowUser");
        }
        public ActionResult ShowUser()
        {
            ViewBag.data = _db.tblemployees.ToList();
            return View();
        }
        public ActionResult DeleteEmployee(int A = 0)
        {
            var data = _db.tblemployees.Find(A);
            _db.tblemployees.Remove(data);
            _db.SaveChanges();
            return RedirectToAction("ShowUser");
        }

    }
}