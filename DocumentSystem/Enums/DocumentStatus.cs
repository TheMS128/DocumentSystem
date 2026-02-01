using System.ComponentModel.DataAnnotations;

namespace DocumentSystem.Enums;

public enum DocumentStatus
{
    [Display(Name = "Создан")] Created,
    [Display(Name = "На рассмотрении")] UnderReview,
    [Display(Name = "Согласовано")] Approved,
    [Display(Name = "Отклонено")] Rejected,
    [Display(Name = "Исполнен")] Completed
}