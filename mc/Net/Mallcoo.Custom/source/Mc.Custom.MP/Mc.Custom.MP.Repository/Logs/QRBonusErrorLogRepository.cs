using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Logs
{
    public class QRBonusErrorLogRepository : CustomBaseRepository_Mongo<QRBonusErrorLog, long>
    {
        public async Task<Tuple<List<QRBonusErrorLog>, long>> GetListAsync(long mallId, int? code, string money, string shopCode, int pageIndex, int pageSize, bool codeNotEqual = false)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            if (pageSize < 1)
            {
                pageSize = 10;
            }
            var filter = Filter.Where(o => o.MallID == mallId);
            if (code.HasValue)
            {
                if (codeNotEqual == true)
                {
                    filter = Filter.And(filter, Filter.Where(o => o.Code != code.Value));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(o => o.Code == code.Value));
                }
            }
            if (!string.IsNullOrEmpty(money))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Money, money));
            }
            if (!string.IsNullOrEmpty(shopCode))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ShopCode, shopCode));
            }
            var count = await CountAsync(filter);
            if (count > 0)
            {
                var list = await GetListAsync(filter, sort: Sort.Descending(o => o.CreateTime), limit: pageSize, skip: ((pageIndex - 1) * pageSize));
                return new Tuple<List<QRBonusErrorLog>, long>(list, count);
            }
            return null;
        }
    }
}
