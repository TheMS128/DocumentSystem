using System.ComponentModel.DataAnnotations;
using DocumentSystem.Enums;

namespace DocumentSystem.ViewModels;

public class DocumentFormViewModel
{
    public int DocumentID { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [Display(Name = "Название документа")]
    public string Title { get; set; }

    [Display(Name = "Описание / Примечание")]
    public string? Content { get; set; }

    [Display(Name = "Статус")] public DocumentStatus Status { get; set; }

    [Display(Name = "Заменить файл")] public IFormFile? UploadedFile { get; set; }

    public string? CurrentFileName { get; set; }

    [Display(Name = "Тип документа")] public int? SelectedTypeId { get; set; }

    [Display(Name = "Отдел")] public int? SelectedDepartmentId { get; set; }

    [Display(Name = "Дело / Проект")] public int? SelectedCaseId { get; set; }
}