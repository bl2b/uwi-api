using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure
{
    public class InventoryDbContext : BaseContext
    {
        public InventoryDbContext(DbContextOptions<LendingDbContext> options, ICurrentUserService currentUserService)
           : base(options, currentUserService)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new CustomerConfiguration());

        }

    }
}
