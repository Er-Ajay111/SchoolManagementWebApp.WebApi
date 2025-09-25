using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolManagementWebApp.DB.Models;

namespace SchoolManagementWebApp.DB.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<StudentRegistration> StudentRegistration_Tbl { get; set; }
    }
}
