using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CitizenUpdateRequestModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int RequestId { get; set; }
    public int CitizenId { get; set; }
    public int RequestedByDepartmentId { get; set; }
    public string RequestedField { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
}