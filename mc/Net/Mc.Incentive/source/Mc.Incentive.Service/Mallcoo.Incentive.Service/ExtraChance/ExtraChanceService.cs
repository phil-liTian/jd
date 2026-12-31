using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Service.Repository.Record;
using MongoDB.Repository;

namespace Mc.Incentive.Service.ExtraChance
{
    /// <summary>
    /// 用户额外参与机会service
    /// </summary>
    public class ExtraChanceService
    {
        #region GetInstance
        private static Lazy<ExtraChanceService> _lazy = new Lazy<ExtraChanceService>(() => { return new ExtraChanceService(); });
        public static ExtraChanceService GetInstance => _lazy.Value;
        private ExtraChanceService() { }
        #endregion

        #region Init
        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync ExtraChanceInfoRepAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// 用户额外参与机会使用记录表 异步仓储
        /// </summary>
        private ExtraChanceUseRecordRepositoryAsync ExtraChanceUseRecordRepAsync => RepositoryContainer.Resolve<ExtraChanceUseRecordRepositoryAsync>();
        #endregion

        #region 在指定满赠子规则中验证是否可使用额外参与机会
        /// <summary>
        /// 在指定满赠子规则中验证是否可使用额外参与机会
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        internal async Task<bool> UseCheck(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            int storeOverCount = await GetExtraChanceCountByIARID(groupID, mallID, userID, ibrID, iarID);

            return storeOverCount > 0;
        }
        #endregion

        #region 在指定满赠子规则中使用额外参与机会

        /// <summary>
        /// 在指定满赠子规则中使用额外参与机会
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="ibrName">满赠基础规则名称</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <param name="iarName">满赠高级规则名称</param>
        /// <param name="mallName"></param>
        /// <returns></returns>
        internal async Task<bool> Use(long groupID, long mallID, long userID, long orderID, long ibrID, string ibrName, long iarID, string iarName, string mallName)
        {
            ExtraChanceInfo eci = await ExtraChanceInfoRepAsync.Use(groupID, mallID, userID, ibrID, iarID);
            if (eci == null) { return false; }

            #region 记录使用情况
            ExtraChanceUseRecord ecuRecord = new ExtraChanceUseRecord()
            {
                ECIID = eci.ID,
                MallID = mallID,
                MallName = mallName,
                OrderID = orderID,
                UserID = userID,
                IBRID = ibrID,
                IARID = iarID,
                IBRName = ibrName,
                IARName = iarName,
                UseTime = DateTime.Now
            };
            await ExtraChanceUseRecordRepAsync.Add(ecuRecord);
            #endregion

            return true;
        }
        #endregion

        #region 获取用户在指定满赠子规则中可以使用的额外参与总机会数量
        /// <summary>
        /// 获取用户在指定满赠子规则中可以使用的额外参与总机会数量
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        internal async Task<int> GetExtraChanceCountByIARID(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            //当用户未登录时，不获取额外参与机会总数量
            if (userID <= 0) { return 0; }

            List<ExtraChanceInfo> eciList = await ExtraChanceInfoRepAsync.GetListByIARCanUse(groupID, mallID, userID, ibrID, iarID);
            if (eciList == null || eciList.Count == 0)
            {
                return 0;
            }
            return eciList.Sum(x => x.StoreOverJoinLimitCount);
        }
        #endregion
    }
}