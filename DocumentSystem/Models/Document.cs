using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DocumentSystem.Enums;

namespace DocumentSystem.Models;

public class Document
{
    [Key]
    public int DocumentID { get; set; }

    [Required(ErrorMessage = "Название документа обязательно.")]
    [StringLength(100)]
    public string Title { get; set; }

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Статус")]
    public DocumentStatus Status { get; set; } = DocumentStatus.Created;

    public string? FilePath { get; set; } 

    public string? OriginalFileName { get; set; }

    [NotMapped]
    [Display(Name = "Файл документа")]
    public IFormFile? UploadedFile { get; set; }

    [Required]
    public string AuthorId { get; set; }

    [ForeignKey("AuthorId")]
    public virtual ApplicationUser Author { get; set; }

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}