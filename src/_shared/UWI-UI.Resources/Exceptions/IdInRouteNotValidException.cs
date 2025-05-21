

using UWI_UI.Resources.Models;

namespace UWI_UI.Resources.Exceptions
{
    public class IdInRouteNotValidException : BaseException
    {
        public IdInRouteNotValidException(string message)
            : base(message)
        {
            var fieldName = GetFieldName(message);

            Errors.Add(new Result
            {
                field = fieldName,
                errors = new List<Error>
                {
                    new Error(fieldName, Constants.Errors.ROUTE_NOT_VALID)
                }
            });
        }

        private string GetFieldName(string message)
        {
            var x1 = message.IndexOf("'");
            var x2 = message.LastIndexOf("'") + 1;

            var fieldName = message.Substring(x1, x2);

            return fieldName;
        }
    }
}
