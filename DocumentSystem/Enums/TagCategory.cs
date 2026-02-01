using System.ComponentModel.DataAnnotations;

namespace DocumentSystem.Enums;

public enum TagCategory
{
    [Display(Name = "Тип документа")] DocumentType,
    [Display(Name = "Отдел")] Department,
    [Display(Name = "Дело / Проект")] Case
}