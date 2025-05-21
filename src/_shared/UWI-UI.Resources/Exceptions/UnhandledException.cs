using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Exceptions
{
    public class UnhandledException : Exception
    {
        public UnhandledException()
            : base("An unhandled exception was thrown.")
        {

        }
    }
}
