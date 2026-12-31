using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Business;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 猫管家小程序配置服务
    /// </summary>
    [DependencyIoc(typeof(CatMallMiniAppConfigService))]
    public class CatMallMiniAppConfigService
    {
        /// <summary>
        /// 猫管家操作记录仓储
        /// </summary>
        private CatMallMiniAppConfigRepository catMallMiniAppConfigAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatMallMiniAppConfigRepository>(); }
        }

        /// <summary>
        /// 获取发券相关的基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<CatMallMiniAppConfig> GetByMallID(long mallID)
        {
            return await catMallMiniAppConfigAsync.Get(mallID);
        }

        /// <summary>
        /// 保存猫管家小程序配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task SaveConfig(CatMallMiniAppConfig config)
        {
            if (config.ID > 0)
            {
                await catMallMiniAppConfigAsync.UpdateOneAsync(x => x.ID == config.ID, config);
            }
            else
            {
                await catMallMiniAppConfigAsync.InsertAsync(config);
            }
        }


        #region 刷数据方法

        /// <summary>
        /// 获取所有的配置数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<CatMallMiniAppConfig>> GetAllMallAppConfig()
        {
            return await catMallMiniAppConfigAsync.GetListAsync();
        }

        public async Task UpdateMallConfig(CatMallMiniAppConfig config)
        {
            if (config.NotifyType == Enum.MsgNotifyType.WxMini || config.NotifyType == Enum.MsgNotifyType.None)
            {
                config.MiniFileUrl = CatCouponCacheConfig.Get("SendCoupon_WXCallback_PicUrl");
                config.FileUrl = CatCouponCacheConfig.Get("SendCoupon_WXCallback_PicUrl");
                config.MsgTitle = "恭喜您已获得优惠券,赶快点击领取吧!";
                config.NotifyType = Enum.MsgNotifyType.WxMini;
                config.Version = 1;
                await catMallMiniAppConfigAsync.UpdateOneAsync(l => l.ID == config.ID, config);
            }
        }

        #endregion
    }
}
