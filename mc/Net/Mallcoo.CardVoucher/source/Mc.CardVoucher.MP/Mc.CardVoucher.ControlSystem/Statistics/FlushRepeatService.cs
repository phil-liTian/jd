using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem
{
    public class FlushRepeatService
    {
        #region 卡券信息-异步仓储

        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 每日核销统计V2-异步仓储
        /// </summary>
        private DailyVerifyStatisticsV2RepositoryAsync dvsV2Rep = RepositoryContainer.Resolve<DailyVerifyStatisticsV2RepositoryAsync>();

        /// <summary>
        /// 累计核销统计V2-异步仓储
        /// </summary>
        private TotalVerifyStatisticsV2RepositoryAsync tvsV2Rep = RepositoryContainer.Resolve<TotalVerifyStatisticsV2RepositoryAsync>();

        /// <summary>
        /// 发券统计（每日）-异步仓储
        /// </summary>
        private DailySCStatisticsRepositoryAsync dscsRep = RepositoryContainer.Resolve<DailySCStatisticsRepositoryAsync>();

        /// <summary>
        /// 发券统计（累计）-异步仓储
        /// </summary>
        private TotalSCStatisticsRepositoryAsync tscsRep = RepositoryContainer.Resolve<TotalSCStatisticsRepositoryAsync>();

        #endregion

        #region GetInstance
        private static readonly Lazy<FlushRepeatService> _lazy = new Lazy<FlushRepeatService>(() => { return new FlushRepeatService(); });
        public static FlushRepeatService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private FlushRepeatService() { }
        #endregion

        public async Task FlushStatisticsRepeat()
        {
            var dvs2Name = "DailyVerifyStatisticsV2表（新版每日核销统计）";
            var tvs2Name = "TotalVerifyStatisticsV2表（新版总核销统计）";
            var dssV2Name = "DailySendCouponStatistics表（新版每日发券统计）";
            var tssV2Name = "TotalSendCouponStatistics表（新版总发券统计）";
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            Console.WriteLine("欢迎使用卡券2.0核销统计重复数据处理工具，请仔细阅读使用说明、并按照要求操作");
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("开始处理“{0}”的重复数据...", dvs2Name);
            await dvsV2Rep.FlushRepeat();
            Console.WriteLine("“{0}”处理流程完成", dvs2Name);

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("开始处理“{0}”的重复数据...", tvs2Name);
            await tvsV2Rep.FlushRepeat();
            Console.WriteLine("“{0}”处理流程完成", tvs2Name);

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("开始处理“{0}”的重复数据...", dssV2Name);
            await dscsRep.FlushRepeat();
            Console.WriteLine("“{0}”处理流程完成", dssV2Name);

            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("开始处理“{0}”的重复数据...", tssV2Name);
            await tscsRep.FlushRepeat();
            Console.WriteLine("“{0}”处理流程完成", tssV2Name);

            Console.WriteLine("------------------------------------------------------");
            sw.Stop();
            Console.WriteLine("本次流程全部完成，共耗时“{0}”毫秒", sw.ElapsedMilliseconds);
            ;
        }
    }
}
