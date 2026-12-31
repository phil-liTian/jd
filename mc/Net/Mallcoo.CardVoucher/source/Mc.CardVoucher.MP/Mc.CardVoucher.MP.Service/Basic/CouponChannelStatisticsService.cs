using Mc.CardVoucher.MP.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    public class CouponChannelStatisticsService
    {
        #region 初始化

        /// <summary>
        /// 卡券渠道投放统计-异步仓储
        /// </summary>
        private CouponChannelStatisticsRepositoryAsync ccsRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CouponChannelStatisticsRepositoryAsync>();
            }
        }

        #endregion

        #region 统计

        /// <summary>
        /// 投放统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">卡券ID</param>
        /// <param name="putInChannelID">投放渠道ID</param>
        /// <param name="count">投放卡券库存数</param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="OperatingName">操作人用户姓名</param>
        /// <returns></returns>
        public async Task<bool> PutOnChannelStatistics(long mallID, long cvrID, string putInChannelID, int count, long operatingID, string OperatingName)
        {
            bool isSuccess = true;

            #region 统计

            if (!await ccsRepAsync.Statistics(mallID, cvrID, putInChannelID, count, operatingID, OperatingName))
            {
                isSuccess = false;
            }

            #endregion

            return isSuccess;
        }

        #endregion
    }
}
