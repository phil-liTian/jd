//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.Repository.Mongo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Mc.Coupon.API.Repository.TaskR
//{
//    /// <summary>
//    /// 领取通知 任务-异步仓储
//    /// </summary>
//    public class SendCouponNoticeTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponNoticeTask, string>
//    {
//        public async Task Add(SendCouponNoticeTask entity)
//        {
//            if (entity == null)
//            {
//                return;
//            }
//            await InsertAsync(entity);
//        }

//        public async Task AddBatch(List<SendCouponNoticeTask> entitys)
//        {
//            if (entitys == null || entitys.Count == 0)
//            {
//                return;
//            }
//            await InsertBatchAsync(entitys);
//        }
//    }
//}
