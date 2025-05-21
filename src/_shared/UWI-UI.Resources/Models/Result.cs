using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Models
{
    /// <summary>
    /// TODO: summary Result
    /// </summary>
    public class Result
    {
        public string field { get; set; }

        public List<Error> errors { get; set; }
    }


    /// <summary>
    /// TODO: summary ResultValidator
    /// </summary>
    public class ResultValidator : AbstractValidator<Result>
    {
        public ResultValidator()
        {
            RuleFor(v => v.field)
                .NotEmpty();

            RuleFor(v => v.errors)
                .NotNull();

            RuleForEach(v => v.errors)
                .SetValidator(new ErrorValidator());

        }
    }
}
