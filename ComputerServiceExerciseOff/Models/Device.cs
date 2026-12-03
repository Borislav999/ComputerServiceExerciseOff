using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerServiceExerciseOff.Models;

public class Device 
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Brand { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Model { get; set; }
    
    [MaxLength(50)]
    public string? SerialNumber { get; set; }
    
    [Required]
    [ForeignKey(nameof(CustomerId))]
    public int CustomerId { get; set; }

    public Customer Customer { get; set; }
    
    ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}