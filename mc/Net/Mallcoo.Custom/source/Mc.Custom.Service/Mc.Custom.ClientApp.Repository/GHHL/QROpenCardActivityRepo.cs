using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.QROpenMallCard;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class QROpenCardActivityRepo : CustomBaseRepository_Mongo<QROpenMallCardSendGiftConfig, long>
    {
        public async Task<QROpenMallCardSendGiftConfig> GetQROpenCardSendGiftConfigAsync(long mallID, long configID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.ID == configID && !o.IsDel);
            var nowDate = DateTime.Now;
            filter = Filter.And(filter, Filter.Lte(e => e.StartTime, nowDate));
            filter = Filter.And(filter, Filter.Gte(e => e.EndTime, nowDate));

            return await GetAsync(filter);
        }


    }

}
