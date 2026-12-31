using EntityFramework.Repository;
using ShoppingMall.Entity.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    public class BCReturnOrderRepository : EFRepository<BatchCustomReturnOrder, long>
    {
        public BCReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        {

        }
    }
}
