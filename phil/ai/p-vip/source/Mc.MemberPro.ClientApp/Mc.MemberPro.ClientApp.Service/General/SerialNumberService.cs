using Mc.MemberPro.ClientApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.General
{
    /// <summary>
    /// 流水号 service
    /// </summary>
    public class SerialNumberService
    {
        #region Init
        /// <summary>
        /// 流水号管理 - 异步仓储
        /// </summary>
        private readonly AutoIncrementedRepositoryAsync AutoIncRepAsync;

        public SerialNumberService(AutoIncrementedRepositoryAsync autoIncrementedRepositoryAsync)
        {
            this.AutoIncRepAsync = autoIncrementedRepositoryAsync;
        }
        #endregion

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<string> GetOrderNo(long mallID)
        {
            var serialNumber = await AutoIncRepAsync.GetSerialNumber(mallID, "Order", "OrderNo");
            return string.Format("{0}_{1}{2}", "MPR", FormatDateTime(DateTime.Now), serialNumber);
        }

        /// <summary>
        /// 将给定日期格式化成固定格式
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
