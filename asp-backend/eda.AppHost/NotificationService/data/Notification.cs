using System.ComponentModel.DataAnnotations.Schema;

namespace NotificationService.data;

[Table("Notification")]
public class Notification
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    public string NotificationType { get; set; }
    public string NotificationBody { get; set; }
    public DateTime NotificationDate { get; set; }
    public bool IsRead { get; set; }
    
}