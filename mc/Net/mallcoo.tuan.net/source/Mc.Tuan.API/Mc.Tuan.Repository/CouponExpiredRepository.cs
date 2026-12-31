using Mc.Tuan.BaseRepository;
using Mc.Tuan.BaseRepository.Mongo;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ICouponExpiredRepository))]
    public class CouponExpiredRepository: BaseRepository_Mongo<CouponExpired,string>,ICouponExpiredRepository
    {
        readonly BaseRepository_Mongo_Sync<CouponExpired,string > _syncRep=new BaseRepository_Mongo_Sync<CouponExpired, string>(); 
        public Task Save(CouponExpired couponExpired)
        {
            return InsertAsync(couponExpired,WriteConcern.Acknowledged);
        }

        public Task<bool> Exists(string id)
        {
            return ExistsAsync(c => c.ID == id);
        }

        public List<CouponExpired> GetListByOrderItemId(string orderItemId)
        {
            return _syncRep.GetList(c => c.OrderItemId == orderItemId);
        }
    }
}
