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
    public class QROpenCardRecordRepo : CustomBaseRepository_Mongo<QROpenMallCardSendGiftRecord, long>
    {
        public async Task<QROpenMallCardSendGiftRecord> GetQROpenCardSendGiftRecordAsync(long mallID, string qrData)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.QRData == qrData && !o.IsUse);
            return await GetAsync(filter);
        }

        public async Task<List<QROpenMallCardSendGiftRecord>> GetQROpenCardSendGiftRecordListAsync(long mallID, long configID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.ConfigID == configID && o.IsUse);
            return await GetListAsync(filter);
        }
    }

}
