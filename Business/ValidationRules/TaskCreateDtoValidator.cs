using Core.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules
{
    public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
    {
        public TaskCreateDtoValidator()
        {
            RuleFor(x=> x.Title)
                .NotEmpty().WithMessage("Başlık zorunludur.")
                .MinimumLength(3).WithMessage("Başlık en az 3 karakter olmalıdır.");
        }
    }
}
