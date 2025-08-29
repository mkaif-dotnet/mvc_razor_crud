using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using mvc_razor_insert.Models;

namespace mvc_razor_insert.Models
{
	public class tblemployee
	{
        [Key]
		public int Empid { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
        public int Age { get; set; }
        public int department { get; set; }
        public int course { get; set; }

    }
}