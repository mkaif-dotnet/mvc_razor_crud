using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace mvc_razor_insert.Models
{
	public class DatabaseContext:DbContext
	{
		public DatabaseContext() : base("kaif")
		{

		}
		public DbSet<tblemployee> tblemployees { get; set; }
		public DbSet<tbldepartment> tbldepartments { get; set; }
		public DbSet<tblcourse> tblcourses { get; set; }
	}
}