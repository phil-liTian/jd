using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class CustomCouponRecordRepo : CustomBaseRepository_Mongo<CustomCouponRecord, long>
    {
        public async Task<List<CustomCouponRecord>> GetCouponRecordAsync(long mallID, string mobile, string idNumber)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Mobile == mobile && o.IDNumber == idNumber);
            var nowDate = DateTime.Now;
            var startTime = nowDate.Date;
            var endTime = startTime.AddDays(1).AddSeconds(-1);
            filter = Filter.And(filter, Filter.Lte(e => e.UpdateTime, endTime));
            filter = Filter.And(filter, Filter.Gte(e => e.UpdateTime, startTime));
            var sort = Sort.Descending(x => x.ID);
            var couponRecordList = await base.GetListAsync(filter, null, sort);
            return couponRecordList;
        }

        public async Task SaveOneRecordAsync(CustomCouponRecord entity)
        {
            if (entity.ID == 0)
            {
                //重复数据判断
                //var _oldData = await GetAsync(o => o.MallID == entity.MallID && o.Mobile == entity.Mobile && o.IDNumber == entity.IDNumber);
                //if (_oldData != null && _oldData.ID != 0)
                //{
                //    entity.ID = _oldData.ID;
                //    await FindOneAndUpdateAsync(o => o.ID == entity.ID, entity);
                //}
                //else
                //{
                    await InsertAsync(entity);
                //}
            }
            else
            {
                await FindOneAndUpdateAsync(o => o.ID == entity.ID, entity);
            }
        }




    }
}
