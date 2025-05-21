using UWI_UI.Resources.Models;

namespace UWI_UI.Resources.Exceptions
{
    public abstract class BaseException : Exception
    {
        public BaseException(string message)
            : base(message)
        {
            Errors = new List<Result>();
        }

        public IList<Result> Errors { get; }
    }
}
