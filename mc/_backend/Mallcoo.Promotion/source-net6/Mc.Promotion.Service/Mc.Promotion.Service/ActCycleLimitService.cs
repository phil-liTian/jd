using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动报名次数限制--周期限制
    /// </summary>
    public class ActCycleLimitService
    {
        #region 仓储与构造
        private readonly ActCyclePersionLimitStatisticsRepo actPersionLimitRepo;
        private readonly ActCycleSessionLimitStatisticsRepo actSessionLimitRepo;
        private readonly ActCycleLimitUseRecordRepo actCycleLimitUseRecordRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActCycleLimitService(ActCyclePersionLimitStatisticsRepo actPersionLimitRepo, ActCycleSessionLimitStatisticsRepo actSessionLimitRepo, 
                                    ActCycleLimitUseRecordRepo actCycleLimitUseRecordRepo)
        {
            this.actPersionLimitRepo = actPersionLimitRepo;
            this.actSessionLimitRepo = actSessionLimitRepo;
            this.actCycleLimitUseRecordRepo = actCycleLimitUseRecordRepo;
        }
        #endregion

        #region 回退
        public async Task DeductionLimit(PromotionOrder order)
        {
            var userLimitEn = await actCycleLimitUseRecordRepo.GetUserUseRecord(mallID: order.MallID, userID: order.UserID, orderNo: (string.IsNullOrEmpty(order.ParentOrderNo) ? order.OrderNo : order.ParentOrderNo));
            if (userLimitEn != null && userLimitEn.ID > 0 && userLimitEn.LimitItemList != null && userLimitEn.LimitItemList.Count>0)
            {
                foreach (var item in userLimitEn.LimitItemList)
                {
                    if (item.IsSession)
                        await ReduceSession(useItem: item, order: order, isUseParentOrder: order.IsParentOrder == 1 ? true : false);
                    else
                        await ReducePerson(useItem: item, order: order, isUseParentOrder: order.IsParentOrder == 1 ? true : false);
                }
                // 用户使用周期限制记录变更

            }
        }
        #endregion

        #region 按场次退
        public async Task ReduceSession(ActCycleLimitUseRecordItem useItem, PromotionOrder order, bool isUseParentOrder)
        {
            try
            {
                var sessionLimitItem = await actSessionLimitRepo.GetAsync(id: useItem.LimitID, readPreference: ReadPreference.PrimaryPreferred);
                if (sessionLimitItem != null && sessionLimitItem.ID > 0)
                {
                    if (isUseParentOrder)
                    {
                        var sessionLimitItemList = new List<SessionLimitItemModel>();
                        foreach (var item in sessionLimitItem.SessionLimitItems)
                        {
                            // 按场次退，一个就是一个场次
                            var findEn = order.SignSessions.Find(x => x.SessionID == item.SessionID);
                            if (findEn != null)
                            {
                                if (item.Count > findEn.Count)
                                {
                                    sessionLimitItemList.Add(new SessionLimitItemModel()
                                    {
                                        SessionID = item.SessionID,
                                        Count = item.Count - findEn.Count
                                    });
                                    item.Count -= findEn.Count;
                                }
                            }
                            else
                            {
                                sessionLimitItemList.Add(item);
                            }
                        }
                        var useCount = sessionLimitItemList.Count > 0 ? sessionLimitItemList.Count : 0;
                        var sessionIdList = sessionLimitItemList.Select(o => o.SessionID).ToList();
                        await actSessionLimitRepo.ReduceUseCount(id: useItem.LimitID, useCount: useCount, sessionIDList: sessionIdList, limitItemModels: sessionLimitItemList);
                    }
                    else
                    {
                        var sessionLimitItemList = new List<SessionLimitItemModel>();
                        foreach (var item in sessionLimitItem.SessionLimitItems)
                        {
                            // 按场次退，一个就是一个场次
                            if (item.SessionID == order.SessionID)
                            {
                                if (item.Count > 1)
                                {
                                    sessionLimitItemList.Add(new SessionLimitItemModel()
                                    {
                                        SessionID = item.SessionID,
                                        Count = item.Count - 1
                                    });
                                    item.Count = item.Count - 1;
                                }
                            }
                            else
                            {
                                sessionLimitItemList.Add(item);
                            }
                        }
                        var useCount = sessionLimitItemList.Count > 0 ? sessionLimitItemList.Count : 0;
                        var sessionIdList = sessionLimitItemList.Select(o => o.SessionID).ToList();
                        await actSessionLimitRepo.ReduceUseCount(id: useItem.LimitID, useCount: useCount, sessionIDList: sessionIdList, limitItemModels: sessionLimitItemList);
                    }
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 按人次退
        public async Task ReducePerson(ActCycleLimitUseRecordItem useItem, PromotionOrder order, bool isUseParentOrder)
        {
            try
            {
                var persionLimitItem = await actPersionLimitRepo.GetAsync(id: useItem.LimitID, readPreference: ReadPreference.PrimaryPreferred);
                if (persionLimitItem != null && persionLimitItem.ID > 0)
                {
                    var isSuccess = await actPersionLimitRepo.ReduceUseCount(id: useItem.LimitID, useCount: isUseParentOrder ? order.SignSessions.Sum(o => o.Count) : 1);
                    if (!isSuccess)
                    {
                        await actPersionLimitRepo.ReduceUseCountToZero(id: useItem.LimitID);
                    }
                }
            }
            catch { }
        }
        #endregion

    }
}
