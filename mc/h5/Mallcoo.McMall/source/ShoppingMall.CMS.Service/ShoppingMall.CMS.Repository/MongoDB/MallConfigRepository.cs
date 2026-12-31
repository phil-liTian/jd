using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class MallConfigRepository : ShoppingMallBaseRepository_Mongo<MallConfig, long>
    {
        #region 修改商户在首页展示的配置信息
        /// <summary>
        /// 修改商户在首页展示的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="isShowShopList">是否在首页展示</param>
        /// <param name="showShopTitle">展示模块标题</param>
        public void UpdateShopShowSetting(long mallID, bool isShowShopList, string showShopTitle, bool canConfigRebate, bool isOpenRebate, long? jdSendPostFeeAccount, long? platformAccount, bool supportMallBrokerage, string mallBrokerageAccount, double mallBrokerageScale)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var update = Update.Set(x => x.IsShowShopList, isShowShopList).Set(x => x.ShowShopTitle, showShopTitle);
            if (canConfigRebate)
            {
                update = update.Set(x => x.IsOpenRebate, isOpenRebate)
                .Set(x => x.JDSendPostFeeAccount, jdSendPostFeeAccount)
                .Set(x => x.PlatformAccount, platformAccount);
            }
            update = update.Set(x => x.SupportMallBrokerage, supportMallBrokerage);
            if (supportMallBrokerage)
            {
                update = update.Set(x => x.MallBrokerageAccount, mallBrokerageAccount)
                   .Set(x => x.MallBrokerageScale, mallBrokerageScale);
            }

            UpdateOne(filter, update);
        }
        #endregion

        /// <summary>
        /// 获取指定商场是否使用公共库
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public bool IsUsePCLByMallID(long mallID)
        {
            MallConfig mallConfig = Get(x => x.MallID == mallID && x.IsUsePCL);
            bool isUsePCL = mallConfig != null ? mallConfig.IsUsePCL : false;
            return isUsePCL;
        }

        /// <summary>
        /// 获取所有积分商城中使用公共库的商场配置
        /// </summary>
        /// <returns></returns>
        public List<MallConfig> GetAllPointMallUsePCL()
        {
            return GetList(x => x.IsPointMall && x.IsUsePCL);
        }

        /// <summary>
        /// 获取所有使用积分商城的商场基本配置
        /// </summary>
        /// <returns></returns>
        public List<MallConfig> GetAllPointMall()
        {
            return GetList(x => x.IsPointMall);
        }

        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <returns></returns>
        public MallConfig GetByMallID(long mid)
        {
            return base.Get(x => x.MallID == mid);
        }
    }
}
