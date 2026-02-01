using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using DocumentSystem.Enums;

namespace DocumentSystem.Models;

public class Tag
{
    [Key] public int TagID { get; set; }

    [Required(ErrorMessage = "Название тега обязательно")]
    [StringLength(30, ErrorMessage = "Максимум 30 символов")]
    public string Name { get; set; }

    [Display(Name = "Категория")] public TagCategory Category { get; set; }

    public virtual ICollection<Document>? Documents { get; set; } = new List<Document>();
}