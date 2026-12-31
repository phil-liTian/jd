using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QROpenMallCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.QROpenMallCard
{
    public class QROpenMallCardSendGiftRecordRepository : CustomBaseRepository_Mongo<QROpenMallCardSendGiftRecord, long>
    {
        public async Task<List<QROpenMallCardSendGiftRecord>> GetListAsync(long mallId, long? configId, bool? isUse)
        {
            var filter = Filter.Eq(o => o.MallID, mallId);
            if (configId.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ConfigID, configId.Value));
            }
            if (isUse.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsUse, isUse.Value));
            }
            return await GetListAsync(filter);
        }

        public async Task<Tuple<List<QROpenMallCardSendGiftRecord>, long>> GetListAsync(long mallId, long? configId, bool? isUse, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(o => o.MallID, mallId);
            if (configId.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ConfigID, configId.Value));
            }
            if (isUse.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsUse, isUse.Value));
            }
            return await TupleList(filter, pageIndex: pageIndex, pageSize
                : pageSize);
        }
    }
}
