using EntityFramework.Repository;
using ShoppingMall.Entity.BatchCustom;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom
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
