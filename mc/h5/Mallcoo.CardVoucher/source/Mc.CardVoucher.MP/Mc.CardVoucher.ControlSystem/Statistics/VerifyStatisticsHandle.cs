using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Statistics
{
    /// <summary>
    /// 按照2.0的核销统计来刷数据
    /// 将老版的券数据刷进新的核销统计表中
    /// </summary>
    public class VerifyStatisticsHandle: Handle
    {
        #region GetInstance

        private static readonly Lazy<VerifyStatisticsHandle> _instance = new Lazy<VerifyStatisticsHandle>(() => new VerifyStatisticsHandle("【2.0核销统计补偿数据】"));
        public static VerifyStatisticsHandle GetInstance
        {
            get { return _instance.Value; }
        }
        /// <summary>
        /// 私有构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private VerifyStatisticsHandle(string serverName) : base(serverName)
        {
            base.isFirst = false;
        }

        #endregion

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            //因为只会执行一次，所以临时处理下，默认为60秒处理10000条
            return TimeSpan.FromMilliseconds(60000);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        protected override Action ProcessWorkAction
        {
            get
            {
                return MakeUpCoupleWithUserMessage;
            }
        }

        /// <summary>
        /// 执行补偿券信息中的用户信息
        /// </summary>
        private void MakeUpCoupleWithUserMessage()
        {
            VerifyStatisticsService.GetInstance.ComplementV2VerifyStatistics().Wait();
        }
    }
}
