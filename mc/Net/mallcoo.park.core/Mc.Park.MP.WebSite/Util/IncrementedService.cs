using Mc.Park.Entity;
using Mc.Park.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Util
{
    public class IncrementedService
    {
        #region GetInstance
        private static Lazy<IncrementedService> _instance = new Lazy<IncrementedService>(() => new IncrementedService());

        public static IncrementedService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private IncrementedService() { }

        AutoIncrementedRepo AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepo>(); }
        }

        /// <summary>
        /// 获取资金增减订单号流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetTradeNo(long mid)
        {
            var no = await AutoIncrementedRep.GetSerialNumberWidthMallID("ShopReduction", "FundInOutNo", mid);
            return string.Format("{0}{1}{2}", "TCJM", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }
    }
}