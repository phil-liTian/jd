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
    public class GiftExchangeRecordLogBusiness
    {
        private static GiftExchangeRecordLogRepo GiftExchangeRecordLogRepo = RepositoryContainer.Resolve<GiftExchangeRecordLogRepo>();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async Task<GiftExchangeRecordLog> GetRecordLogByRID(long rid)
        {
            return await GiftExchangeRecordLogRepo.GetModel(rid);
        }

        public static async Task UpdateRecordLog(GiftExchangeRecordLog log)
        {
            await GiftExchangeRecordLogRepo.UpdateModel(log);
        }
    }
}
