using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QROpenMallCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class QROpenMallCardRepository : CustomBaseRepository_Mongo<QROpenMallCardInfo, long>
    {
        public async Task<Tuple<List<QROpenMallCardInfo>, long>> GetList(long mallID, int pageSize, int pageIndex, bool? isUse = null, string cardNo = "", string mobile = "")
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (isUse.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.IsUse == isUse.Value));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filter = Filter.And(filter, Filter.Where(o => o.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Mobile == mobile));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<QROpenMallCardInfo>, long>(list, count);
        }

        public async Task<List<QROpenMallCardInfo>> GetList(long mallID)
        {
            return await base.GetListAsync(Filter.Where(o => o.MallID == mallID));
        }
    }
}
