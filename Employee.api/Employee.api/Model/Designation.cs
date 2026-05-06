using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Model
{   
    [Table("designationTbl")]
    public class Designation
    {
        internal object destinationId;
        internal object destinationName;

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int designationId { get; set; }
        public int departmentId { get; set; }
        [Required, MaxLength(50)]
        public string designationName { get; set; } = string.Empty;
    }
}
