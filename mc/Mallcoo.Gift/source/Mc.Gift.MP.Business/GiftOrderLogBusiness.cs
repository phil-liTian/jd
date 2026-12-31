using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;

namespace Mc.Gift.MP.Business
{
    public class GiftOrderLogBusiness
    {
        private static GiftOrderLogRepo giftOrderLogRepo = RepositoryContainer.Resolve<GiftOrderLogRepo>();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<List<GiftOrderLog>> GetLogListByOID(long oid)
        {
            return await giftOrderLogRepo.GetListAsync(GiftOrderLogRepo.Filter.Where(e=>e.OrderID == oid), sort: GiftOrderLogRepo.Sort.Ascending(e=>e.ID));
        }

        public static async Task InsertAsync(GiftOrderLog log) {
            await giftOrderLogRepo.InsertAsync(log);
        }
    }
}
