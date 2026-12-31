using System;
using System.Threading.Tasks;
using Mc.Incentive.Business;
using Mc.Incentive.Service.Repository.Other;
using MongoDB.Repository;

namespace Mc.Incentive.Service.Other
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    public class AutoIncrementedService
    {
        #region 仓储实例化
        /// <summary>
        /// 标准版商户-异步仓储
        /// </summary>
        private static AutoIncrementedRepositoryAsync aiRepAsync
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance

        private static readonly Lazy<AutoIncrementedService> _Lazy = new Lazy<AutoIncrementedService>(() => { return new AutoIncrementedService(); });

        public static AutoIncrementedService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private AutoIncrementedService()
        {
        }

        #endregion GetInstance

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetOrderNumber(long mid)
        {
            var no = await aiRepAsync.GetSerialNumberWidthMallID("IncentiveOrder", "OrderNumber", mid);
            return string.Format("{0}{1}{2}", "MZ", FormatDateTime_Y(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return CommonBusiness.ConvertHex(value);

        }

        private string FormatDateTime_Y(DateTime time)
        {
            var value = time.ToString("yyyyMMdd");
            return value.Substring(2);
        }
    }
}