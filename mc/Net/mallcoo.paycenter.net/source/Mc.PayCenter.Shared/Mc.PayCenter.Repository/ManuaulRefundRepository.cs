using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Util;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using System.Linq.Expressions;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 手动退款单仓储
    /// </summary>
    [DependencyIoc(typeof(ManualRefundRepository))]
    public class ManualRefundRepository : EFRepositoryBase<ManualRefundOrder>
    {
        static ManualRefundRepository _instance;
        public static ManualRefundRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ManualRefundRepository))
                        _instance = new ManualRefundRepository();
                }
                return _instance;
            }
        }

        public async Task<Tuple<List<ManualRefundOrder>, long>> GetPage(ManualRefundState state, string id, string orderNo, string transNo, string buyer,
            string channel, long mallId, int pageIndex, int pageSize)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                IQueryable<ManualRefundOrder> iQueryable = dbSet.Where(x => x.MallID == mallId);
                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }

                if (state != ManualRefundState.None)
                    iQueryable = iQueryable.Where(a => a.State == state);
                if (!string.IsNullOrEmpty(orderNo))
                    iQueryable = iQueryable.Where(a => a.OrderNo == orderNo);
                if (!string.IsNullOrEmpty(transNo))
                    iQueryable = iQueryable.Where(a => a.TransactionId == transNo);
                if (!string.IsNullOrEmpty(buyer))
                    iQueryable = iQueryable.Where(a => a.ReciveThirdId == buyer);
                List<int> channels = null;
                if (!string.IsNullOrEmpty(channel) && channel != "0")
                {
                    channels = new List<int>();
                    var ary = channel.Split(',');
                    foreach (var c in ary)
                    {
                        int chan;
                        if (int.TryParse(c, out chan))
                        {
                            channels.Add(chan);
                        }
                    }
                }
                if (channels != null)
                    iQueryable = iQueryable.Where(a => channels.Contains(a.Channel));

                if (!string.IsNullOrEmpty(id))
                    iQueryable = iQueryable.Where(a => a.Id == id);


                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.CreateTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<ManualRefundOrder>, long>(list, count);
            }
        }

        public bool UpdateManualState(string id, string processName, long processId)
        {
            using (var context = CreateContext())
            {
                var sql = $"update manualrefundorder Set ProcessTime ='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,ProcessUserId={processId} ,ProcesserName='{processName}',State=4 where id='{id}' and State=1";
                return context.Database.ExecuteSqlRaw(sql) > 0;
            }
        }
    }
}
