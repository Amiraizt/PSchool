using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Application.ViewModels.Parent
{
    public class UpdateParentViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string HomeAddress { get; set; }
        public string HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? WorkAddress { get; set; }
        public int Children { get; set; }
    }
}
