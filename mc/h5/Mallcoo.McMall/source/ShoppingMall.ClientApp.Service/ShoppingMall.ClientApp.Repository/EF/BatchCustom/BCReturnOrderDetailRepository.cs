using EntityFramework.Repository;
using ShoppingMall.Entity.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF.BatchCustom
{
    /// <summary>
    /// 批量下单退单明细
    /// </summary>
    public class BCReturnOrderDetailRepository : EFRepository<BatchCustomReturnOrderDetail, long>
    {
        public BCReturnOrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        {

        }
    }
}
