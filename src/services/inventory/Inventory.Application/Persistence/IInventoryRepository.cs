using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UWI_UI.Resources.Interfaces;

namespace Inventory.Application.Persistence
{
    public interface IInventoryRepository<T> : IGenericRepository<T> where T : class
    {
        //User GetUserByUsernamePassword(RequestTokenDto request);
    }
}
