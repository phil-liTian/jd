using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
using Mc.CardVoucher.TS.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service
{
    /// <summary>
    /// 券统计service
    /// </summary>
    public class StatisticsService
    {
        #region GetInstance
        private static readonly Lazy<StatisticsService> _lazy = new Lazy<StatisticsService>(() => { return new StatisticsService(); });
        public static StatisticsService GetInstance => _lazy.Value;
        private StatisticsService() { }
        #endregion

        #region Init
        /// <summary>
        /// 每日发券统计-异步仓储
        /// </summary>
        private DailySCStatisticsRepositoryAsync dscsRepAsync => RepositoryContainer.Resolve<DailySCStatisticsRepositoryAsync>();

        /// <summary>
        /// 累计发券统计-异步仓储
        /// </summary>
        private TotalSCStatisticsRepositoryAsync tscsRepAsync => RepositoryContainer.Resolve<TotalSCStatisticsRepositoryAsync>();

        /// <summary>
        /// 每日核销统计-异步仓储
        /// </summary>
        private DailyVerifyStatisticsV2RepositoryAsync dvsRepAsync => RepositoryContainer.Resolve<DailyVerifyStatisticsV2RepositoryAsync>();

        /// <summary>
        /// 累计核销统计-异步仓储
        /// </summary>
        private TotalVerifyStatisticsV2RepositoryAsync tvsRepAsync => RepositoryContainer.Resolve<TotalVerifyStatisticsV2RepositoryAsync>();
        #endregion

        #region 商场/商户 发券统计

        /// <summary>
        /// 商场/商户 发券统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="sendType">发券方</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task SendStatistics(long mallID, long shopID, long cvrID, OperationMethod sendType, int statisticCount = 1)
        {
            /*
             * 发券统计说明如下：
             * 统计类别 商场ID      商户ID      券模板ID      统计数量
             * 商场：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1
             *       
             * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
             *       2. MallID   +  ShopID   +         0   ->       +1
             *       
             * 总和：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1 
             * 注：
             * 1.若发券方是商场，则仅记录“商场”和“总和”
             * 2.若发券方是商户，则仅记录“商户”和“总和”
             * 3.“商场”和“商户”相互独立，“商户”发券时，不会在“商场”中操作统计数量
             */

            if (sendType == OperationMethod.None)
            {
                return;
            }

            long createTimeCount = Mc.Util.TimeHelper.GetDaysNumber();
            if (sendType == OperationMethod.Mall)    //商场统计
            {
                StatisticsType sType = StatisticsType.Mall;
                #region 每日发券统计
                //1. 商场每日发券
                await dscsRepAsync.Statistics(mallID, 0, 0, createTimeCount, sType, statisticCount);
                //2. 商场下的券模板每日发券
                await dscsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, sType, statisticCount);
                #endregion
                #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
                await tscsRepAsync.Statistics(mallID, 0, 0, sType, statisticCount);
                await tscsRepAsync.Statistics(mallID, 0, cvrID, sType, statisticCount);
                #endregion
            }
            else if (sendType == OperationMethod.Shop && shopID > 0) //商户统计
            {
                StatisticsType sType = StatisticsType.Shop;
                #region 每日发券统计
                //1. 商场下的商户每日发券
                await dscsRepAsync.Statistics(mallID, shopID, 0, createTimeCount, sType, statisticCount);
                //2. 商场下的商户下的券模板每日发券
                await dscsRepAsync.Statistics(mallID, shopID, cvrID, createTimeCount, sType, statisticCount);
                #endregion
                #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
                await tscsRepAsync.Statistics(mallID, shopID, 0, sType, statisticCount);
                await tscsRepAsync.Statistics(mallID, shopID, cvrID, sType, statisticCount);
                #endregion
            }
            //总和统计（商场 + 商户）
            StatisticsType sumType = StatisticsType.MallShopSum;
            #region 每日发券统计
            await dscsRepAsync.Statistics(mallID, 0, 0, createTimeCount, sumType, statisticCount);
            await dscsRepAsync.Statistics(mallID, 0, cvrID, createTimeCount, sumType, statisticCount);
            #endregion
            #region 累计发券统计（维度与统计方法与每日发券统计完全一致）
            await tscsRepAsync.Statistics(mallID, 0, 0, sumType, statisticCount);
            await tscsRepAsync.Statistics(mallID, 0, cvrID, sumType, statisticCount);
            #endregion
        }

        #endregion

        #region 商场/商户 核销统计
        /// <summary>
        /// 商场/商户 核销统计
        /// </summary>
        /// <param name="mallID">核销商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人名称</param>
        /// <param name="verifyType">核销方</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        public async Task VerifyStatistics_Count(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod verifyType, int statisticCount = 1)
        {
            await VerifyStatistics(mallID, shopID, cvrID, operaID, operaName, verifyType, 1, statisticCount);
        }
        #endregion

        //#region 商场/商户 核销券的撤销核销统计
        ///// <summary>
        ///// 商场/商户 撤销核销统计（统计该商户核销的券中，有多少是被撤销的）
        ///// 商场/商户 
        ///// </summary>
        ///// <param name="mallID">核销商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="cvrID">券模板ID</param>
        ///// <param name="operaID">操作人ID</param>
        ///// <param name="operaName">操作人名称</param>
        ///// <param name="cancelVerifyType">撤销核销方</param>
        ///// <param name="verifyTime">核销时间（注意是核销时间）</param>
        ///// <returns></returns>
        //public async Task VerifyStatistics_CancelCount(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod cancelVerifyType, DateTime verifyTime)
        //{
        //    await VerifyStatistics(mallID, shopID, cvrID, operaID, operaName, cancelVerifyType, 2, time: verifyTime);
        //}
        //#endregion

        #region 商场/商户 核销/撤销核销 统计
        /// <summary>
        /// 商场/商户 核销/撤销核销 统计
        /// </summary>
        /// <param name="mallID">核销/撤销核销 商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="operaID">操作人ID</param>
        /// <param name="operaName">操作人名称</param>
        /// <param name="verifyType">核销方</param>
        /// <param name="type">统计（1：核销统计，2：撤销核销）</param>
        /// <param name="statisticCount">统计数量（默认+1）</param>
        /// <returns></returns>
        private async Task VerifyStatistics(long mallID, long shopID, long cvrID, long operaID, string operaName, OperationMethod verifyType, int type = 1, int statisticCount = 1, DateTime? time = null)
        {
            /*
             * 核销统计说明如下：
             * 统计类别 商场ID      商户ID      券模板ID      统计数量
             * 商场：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1
             *       
             * 商户：1. MallID   +  ShopID   +     CVRID   ->       +1
             *       2. MallID   +  ShopID   +         0   ->       +1
             *       
             * 总和：1. MallID   +       0   +     CVRID   ->       +1
             *       2. MallID   +       0   +         0   ->       +1 
             * 注：
             * 1.若核销方是商场，则仅记录“商场”和“总和”
             * 2.若核销方是商户，则仅记录“商户”和“总和”
             * 3.“商场”和“商户”相互独立，“商户”核销时，不会在“商场”中操作统计数量
             */
            if (verifyType == OperationMethod.None)
            {
                return;
            }
            if (!time.HasValue)
            {
                time = DateTime.Now;
            }
            long createTimeCount = Mc.Util.TimeHelper.GetAppointDaysNumber(time.Value);

            //核销
            Func<long, long, long, long, long, string, StatisticsType, int, Task<DailyVerifyStatisticsV2>> func_dvs = dvsRepAsync.Statistics;
            Func<long, long, long, long, string, StatisticsType, int, Task<TotalVerifyStatisticsV2>> func_tvs = tvsRepAsync.Statistics;
            //if (type == 2)
            //{
            //    //撤销核销
            //    func_dvs = dvsRepAsync.CancelStatistics;
            //    func_tvs = tvsRepAsync.CancelStatistics;
            //}
            if (verifyType == OperationMethod.Mall)  //商场统计
            {
                StatisticsType sType = StatisticsType.Mall;
                #region 每日核销统计
                //1. 商场每日 核销/撤销核销
                await func_dvs(mallID, 0, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                //2. 商场下的券模板每日 核销/撤销核销
                await func_dvs(mallID, 0, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                #endregion
                #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
                await func_tvs(mallID, 0, 0, operaID, operaName, sType, statisticCount);
                await func_tvs(mallID, 0, cvrID, operaID, operaName, sType, statisticCount);
                #endregion
            }
            else if (verifyType == OperationMethod.Shop && shopID > 0)   //商户统计
            {
                StatisticsType sType = StatisticsType.Shop;
                #region 每日核销统计
                //1. 商场下的商户每日 核销/撤销核销
                await func_dvs(mallID, shopID, 0, createTimeCount, operaID, operaName, sType, statisticCount);
                //2. 商场下的商户下的券模板每日 核销/撤销核销
                await func_dvs(mallID, shopID, cvrID, createTimeCount, operaID, operaName, sType, statisticCount);
                #endregion
                #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
                await func_tvs(mallID, shopID, 0, operaID, operaName, sType, statisticCount);
                await func_tvs(mallID, shopID, cvrID, operaID, operaName, sType, statisticCount);
                #endregion
            }
            StatisticsType sumType = StatisticsType.MallShopSum;
            #region 每日核销统计
            await func_dvs(mallID, 0, 0, createTimeCount, operaID, operaName, sumType, statisticCount);
            await func_dvs(mallID, 0, cvrID, createTimeCount, operaID, operaName, sumType, statisticCount);
            #endregion
            #region 累计核销统计（维度与统计方法与每日核销统计完全一致）
            await func_tvs(mallID, 0, 0, operaID, operaName, sumType, statisticCount);
            await func_tvs(mallID, 0, cvrID, operaID, operaName, sumType, statisticCount);
            #endregion
        }
        #endregion
    }
}
