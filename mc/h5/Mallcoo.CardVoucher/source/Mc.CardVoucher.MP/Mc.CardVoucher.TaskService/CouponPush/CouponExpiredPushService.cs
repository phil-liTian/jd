using System;
using System.Threading.Tasks;
using Mc.CardVoucher.MP.Service;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 券即将过期消息推送任务
    /// </summary>
    public class CouponExpiredPushService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息服务
        /// </summary>
        private static PushHisService phService = new PushHisService();

        #endregion

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            try
            {
                await phService.ExpiredCouponPush(ConfigHelper.GetPushQueueTime).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredPushService Error，Message：{0}", ex.ToString());
            }
        }

        #endregion
    }
}
