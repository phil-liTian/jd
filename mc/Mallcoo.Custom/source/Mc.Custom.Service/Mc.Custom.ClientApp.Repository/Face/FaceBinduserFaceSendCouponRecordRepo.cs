using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Face;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Face
{
    public class FaceBinduserFaceSendCouponRecordRepo : CustomBaseRepository_Mongo<FaceBinduserFaceSendCouponRecord, long>
    {
        public async Task AddAsync(FaceBinduserFaceSendCouponRecord entity)
        {
            entity.CreateTime = DateTime.Now;
            await InsertAsync(entity);
        }

        public async Task<bool> Exists(long mallId, long uid)
        {
            return await ExistsAsync(o => o.MallID == mallId && o.UID == uid);
        }
    }
}
