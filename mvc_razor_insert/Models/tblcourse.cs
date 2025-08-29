using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using mvc_razor_insert.Models;
using System.ComponentModel.DataAnnotations;

namespace mvc_razor_insert.Models
{
	public class tblcourse
	{
		[Key]
		public int courseid { get; set; }
		public int departmentid { get; set; }
		public string coursename { get; set; }
	}
}