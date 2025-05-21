using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Interfaces
{
    public interface IIdentityFields
    {
        Guid created_by { get; }
        DateTime created_date { get; }
        Guid last_updated_by { get; }
        DateTime last_updated_date { get; }
    }
}
