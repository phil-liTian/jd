using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.RMIS
{
    /// <summary>
    /// 昂捷 调用帮助类
    /// </summary>
    public class RMIS_APIUtil
    {
        #region GetInstance
        private static Lazy<RMIS_APIUtil> _lazy = new Lazy<RMIS_APIUtil>(() => new RMIS_APIUtil());
        public static RMIS_APIUtil GetInstance => _lazy.Value;
        private RMIS_APIUtil() { }
        #endregion

        /// <summary>
        /// 订单号截断前缀
        /// </summary>
        private const string ORDER_NO_CUT_PREFIX = "smo";

        /// <summary>
        /// 订单号截断前缀
        /// </summary>
        private const string REFUND_NO_CUT_PREFIX = "rfd";

        /// <summary>
        /// 机构信息记录
        /// </summary>
        private StoreInfo storeInfo = null;

        /// <summary>
        /// 更新时间间隔（单位：分钟）
        /// </summary>
        private const int updateIntervalMinute = 10;

        #region 获取机构信息
        /// <summary>
        /// 获取猫酷商场对应的机构ID
        /// </summary>
        /// <param name="mallID">猫酷商场ID</param>
        /// <returns></returns>
        public string GetStoreID(long mallID, Func<long, MallConfig> getMallConfigFunc)
        {
            if (CheckStoreInterval())
            {
                MallConfig mallConfig = getMallConfigFunc(mallID);
                storeInfo = new StoreInfo()
                {
                    StoreID = mallConfig.MallCode,
                    LastUpdateTime = DateTime.Now
                };
                return storeInfo.StoreID;
            }

            return storeInfo.StoreID;

            //return "1001";
        }

        /// <summary>
        /// 检查机构信息是否需要更新
        /// </summary>
        /// <returns></returns>
        private bool CheckStoreInterval()
        {
            if (storeInfo == null)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(storeInfo.StoreID))
            {
                return true;
            }

            if (storeInfo.LastUpdateTime < DateTime.Now.AddMinutes(-updateIntervalMinute))
            {
                return true;
            }

            return false;
        }
        #endregion

        /// <summary>
        /// 将猫酷订单号截取到最多 20位（因为昂捷只支持最多20位）
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public string ConvertOrderNoToRMIS(string orderNo)
        {
            return orderNo.Replace(ORDER_NO_CUT_PREFIX, "");
        }

        /// <summary>
        /// 将猫酷退款单号截取到最多 20位（因为昂捷只支持最多20位）
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        public string ConvertRefundNoToRMIS(string refundNo)
        {
            return refundNo.Replace(REFUND_NO_CUT_PREFIX, "");
        }

        /// <summary>
        /// 获取订单支付信息中的CType
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public string GetOrderPayCType(PayType payType)
        {
            string cType;
            switch (payType)
            {
                case PayType.WxMin:
                    cType = "3线上订单补录-微信";
                    break;
                case PayType.Injoyminwallet:
                    cType = "3线上订单补录-储值卡";
                    break;
                default:
                    cType = "3线上订单补录-其他";
                    break;
            }
            return cType;
        }
    }

    #region 机构基本信息
    /// <summary>
    /// 机构基本信息
    /// </summary>
    public class StoreInfo
    {
        public string StoreID { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime LastUpdateTime { get; set; }
    }
    #endregion
}
