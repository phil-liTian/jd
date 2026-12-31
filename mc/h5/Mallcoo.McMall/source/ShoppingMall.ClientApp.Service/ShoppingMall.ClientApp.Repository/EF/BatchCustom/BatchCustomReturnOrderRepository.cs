using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ShoppingMall.ClientApp.Repository.EF.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    public class BatchCustomReturnOrderRepository : EFRepository<BatchCustomReturnOrder, long>
    {
        public BatchCustomReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
         : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 获取最新的一条退款记录
        /// </summary>
        /// <param name="work"></param>
        /// <param name="bcOrderID"></param>
        /// <returns></returns>
        public BatchCustomReturnOrder GetByOrderId(UnitOfWork work ,long bcOrderID)
        {
           return work.BatchCustomReturnOrderRep.GetList(x => x.BCOrderID == bcOrderID && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel).OrderByDescending(x=>x.ID).FirstOrDefault();
        }
    }
}
