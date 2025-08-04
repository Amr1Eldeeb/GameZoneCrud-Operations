using System.ComponentModel.DataAnnotations;

namespace GameZone.Models
{
    public class BaseEntity
    {
        [MaxLength(250)]
        public int Id { get; set; }
        [MaxLength(2500)]
        public string Name { get; set; } = string.Empty;
    
    }
}
