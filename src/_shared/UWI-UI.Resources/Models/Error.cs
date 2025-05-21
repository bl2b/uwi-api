using FluentValidation;
using FluentValidation.Results;
using Lending.Resources;
using Lending.Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Models
{
    /// <summary>
    /// TODO: summary Error
    /// </summary>
    /// 
    /// <summary>
    /// TODO: summary Error
    /// </summary>
    public class Error
    {
        private readonly string _token;

        private string _code;
        private string _message;

        //private static Dictionary<string, string> _errormappings = new Dictionary<string, string>
        //{
        //    { "ExactLengthValidator", "exact_length" },
        //    { "EmailValidator", "email" },
        //    { "NotEmptyValidator", "not_empty" },
        //};

        public Error()
        {

        }

        public Error(string fieldName, Code code)
        {
            _code = code.name;
            _message = fieldName + " " + code.description;
        }

        public Error(string token)
        {
            _token = token;
        }

        public string code
        {
            get
            {
                return ParseCode(_code);
            }
            set
            {
                _code = value;
            }
        }

        public string message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
            }
        }


        private string ParseCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return "error";

            var index = code.LastIndexOf("Validator");

            if (index > 0)
                code = code.Substring(0, index);

            var temp = code.Substring(0, 1);

            for (int i = 1; i < code.Length; i++)
            {
                if (Char.IsUpper(code[i]))
                    temp += "_";

                temp += code[i];
            }

            return temp.ToLower();
        }
    }


    /// <summary>
    /// TODO: summary ErrorValidator
    /// </summary>
    public class ErrorValidator : AbstractValidator<Error>
    {
        public ErrorValidator()
        {
            RuleFor(v => v.code)
                .NotEmpty();

            RuleFor(v => v.message)
                .NotEmpty();
        }
    }
}
