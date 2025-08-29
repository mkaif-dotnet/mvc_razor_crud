namespace mvc_razor_insert.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mg2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.tblcourses",
                c => new
                    {
                        courseid = c.Int(nullable: false, identity: true),
                        departmentid = c.Int(nullable: false),
                        coursename = c.String(),
                    })
                .PrimaryKey(t => t.courseid);
            
            CreateTable(
                "dbo.tbldepartments",
                c => new
                    {
                        departmentid = c.Int(nullable: false, identity: true),
                        departmentname = c.String(),
                    })
                .PrimaryKey(t => t.departmentid);
            
            AddColumn("dbo.tblemployees", "department", c => c.Int(nullable: false));
            AddColumn("dbo.tblemployees", "course", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.tblemployees", "course");
            DropColumn("dbo.tblemployees", "department");
            DropTable("dbo.tbldepartments");
            DropTable("dbo.tblcourses");
        }
    }
}
