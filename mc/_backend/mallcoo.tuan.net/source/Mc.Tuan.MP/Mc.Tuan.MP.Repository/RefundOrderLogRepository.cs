using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 退款订单变更记录
    /// </summary>
    [DependencyIoc(typeof(RefundOrderLogRepository))]
    public class RefundOrderLogRepository : EFRepositoryBase<RefundOrderLog, RefundOrderLogConfig>
    {

        public bool InsertRefundOrderLog(RefundOrderLog order)
        {
            if (string.IsNullOrEmpty(order.ID))
                order.GenerateId();
            order.CreateTime = DateTime.Now;
            using (var context = CreateContext())
            {
                context.EntitySet.Add(order);
                return context.SaveChanges() == 1;
            }
        }
    }
}
