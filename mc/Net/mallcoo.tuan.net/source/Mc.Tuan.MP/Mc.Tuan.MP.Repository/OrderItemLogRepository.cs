using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;

namespace Mc.Tuan.MP.Repository
{

    [DependencyIoc(typeof(OrderItemLogRepository))]
    public class OrderItemLogRepository : EFRepositoryBase<OrderItemLog, OrderItemLogConfig>
    {
        public bool Insert(OrderItemLog log)
        {
            if (string.IsNullOrEmpty(log.ID))
                log.GenerateId();
            log.Time = DateTime.Now;
            using (var context = CreateContext())
            {
                context.EntitySet.Add(log);
                return context.SaveChanges() == 1;
            }
        }
    }
}
