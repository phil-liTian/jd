using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.WebApi.Repository.WxCoupon;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    /// <summary>
    /// 
    /// </summary>
    public class UseNoticeService
    {
        #region GetInstance
        private static Lazy<UseNoticeService> _lazy = new Lazy<UseNoticeService>(() => { return new UseNoticeService(); });
        public static UseNoticeService GetInstance => _lazy.Value;
        private UseNoticeService() { }
        #endregion

        private UseNoticeTaskRepoAsync useNoticeTaskRep = RepositoryContainer.Resolve<UseNoticeTaskRepoAsync>();

        /// <summary>
        /// 新增核销通知第三方任务
        /// </summary>
        /// <param name="stockID">微信券批次ID</param>
        /// <param name="couponID">券ID</param>
        /// <param name="wxContent">微信原始内容</param>
        /// <returns></returns>
        public async Task AddUseNoticeTask(string stockID, string couponID, string wxContent)
        {
            UseNoticeTask unTask = new UseNoticeTask()
            {
                StockID = stockID,
                CouponID = couponID,
                Request = wxContent
            };

            await useNoticeTaskRep.Add(unTask);
        }
    }
}
