using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DocumentSystem.Models;

public class Document
{
    [Key]
    public int DocumentID { get; set; }

    [Required(ErrorMessage = "Название документа обязательно.")]
    [StringLength(100, ErrorMessage = "Максимум 100 символов.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Содержимое обязательно.")]
    public string Content { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required]
    public string AuthorId { get; set; }

    [ForeignKey("AuthorId")]
    public virtual ApplicationUser Author { get; set; }

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}