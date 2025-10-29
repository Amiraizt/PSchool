using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Core
{
    public class Parent : User
    {
        public string HomeAddress { get; set; }
        public string HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? WorkAddress { get; set; }
        public int Children { get; set; }
        public ICollection<Student>? Students { get; set; }
    }
}
