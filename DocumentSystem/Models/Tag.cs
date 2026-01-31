using System.ComponentModel.DataAnnotations;

namespace DocumentSystem.Models;

public class Tag
{
    [Key]
    public int TagID { get; set; }

    [Required]
    [StringLength(30)]
    public string Name { get; set; }

    public virtual ICollection<Document> Documents { get; set; }
}