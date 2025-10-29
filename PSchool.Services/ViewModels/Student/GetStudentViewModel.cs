using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Application.ViewModels.Parent
{
    public class GetStudentViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Grade { get; set; }
        public int Siblings { get; set; }
        public int ParentId { get; set; }
        public string ParentName { get; set; }
    }
}
