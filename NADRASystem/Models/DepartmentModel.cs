using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class DepartmentModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; }
    public string DepartmentType { get; set; }
    public bool IsActive { get; set; } = true;
}