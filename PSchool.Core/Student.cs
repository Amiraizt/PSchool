using System.ComponentModel.DataAnnotations.Schema;

namespace PSchool.Core
{
    public class Student : User
    {
        public int Grade { get; set; }
        public int Siblings { get; set; }
        public int ParentId { get; set; }
        [ForeignKey("ParentId")]
        public Parent Parent { get; set; }
    }
}
