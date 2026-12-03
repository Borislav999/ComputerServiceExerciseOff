using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerServiceExerciseOff.Models;

public class RepairOrder
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [ForeignKey(nameof(DeviceId))]
    public int DeviceId { get; set; }
    
    [Required]
    [MaxLength(300)]
    public string ReportedProblem { get; set; }
    
    [Required]
    public DateTime CreatedOn { get; set; }
    
    public bool IsCompleted { get; set; }
    
    public Device Device { get; set; }
    
    ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
}