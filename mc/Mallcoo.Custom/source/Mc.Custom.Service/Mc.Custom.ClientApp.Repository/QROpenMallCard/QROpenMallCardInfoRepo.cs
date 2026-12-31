using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QROpenMallCard;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.QROpenMallCard
{
    public class QROpenMallCardInfoRepo : CustomBaseRepository_Mongo<QROpenMallCardInfo, long>
    {
        public async Task UseOne(long mallId, long qrId, long uid, string mobile)
        {
            var where = Filter.Where(o => o.ID == qrId);
            var updater = Builders<QROpenMallCardInfo>.Update.Set(o => o.UID, uid).Set(o => o.Mobile, mobile).Set(o => o.IsUse, true).Set(o => o.UseTime, DateTime.Now);
            await UpdateOneAsync(where, updater);
        }
    }
}
