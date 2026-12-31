
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif

namespace Mc.ClientUser.Repository
{
    public class BonusHistoryUserRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<BonusHistoryUser, long>
    {

        public async Task<BonusHistoryUser> GetDetallsById(long uId, long Id)
        {
            var listFilter = new List<FilterDefinition<BonusHistoryUser>>();
            listFilter.Add(Filter.Eq(x => x.UserID, uId));
            listFilter.Add(Filter.Eq(x => x.ID, Id));
            return (await GetListAsync(Filter.And(listFilter))).FirstOrDefault();
        }



        /// <summary>
        /// 用户积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusHistoryUser>> GetList(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID: refID, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bonusVerifyStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 用户积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<BonusHistoryUser>, long>> GetTupleList(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID: refID, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bonusVerifyStatus,bonusAsyncStatus:bonusAsyncStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            long count = await CountAsync(filter);

            return new Tuple<List<BonusHistoryUser>, long>(list, count);
        }
        /// <summary>
        /// 获取用户积分历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null)
        {
            var filter = GetFilter(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: status, bonusType: bonusType, refID: refID, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bonusVerifyStatus, bonusAsyncStatus:bonusAsyncStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus);
            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<BonusHistoryUser>> GetListByRefreshData(int pageSize = 0, long? id = null)
        {
            FilterDefinition<BonusHistoryUser> filter;
            if (id.HasValue)
            {
                filter = GetFilterByRefreshData(id: id.Value);
            }
            else
            {
                filter = GetFilterByRefreshData();
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }
        public FilterDefinition<BonusHistoryUser> GetFilter(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null, long? id = null)
        {
            List<FilterDefinition<BonusHistoryUser>> filterList = new List<FilterDefinition<BonusHistoryUser>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (bonusStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.BonusTime, bonusStartTime.Value));
            }
            if (bonusEndTime.HasValue)
            {
                var endtime = bonusEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.BonusTime, endtime));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, (Status)status));
            }

            if (bonusType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.BonusAction, (Mc.ClientUser.Enum.BonusAction)bonusType.Value));
            }
            if (!string.IsNullOrEmpty(refID))
            {
                filterList.Add(Filter.Eq(x => x.RefID, refID));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardNo));

            }

            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                var endtime = createEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }

            if (bonusVerifyStatus.HasValue)
            {
                //filterList.Add(Filter.Eq(x => x.BonusVerifyStatus, bonusVerifyStatus.Value));
                if (bonusVerifyStatus.Value == BonusVerifyStatus.Normal)
                {
                    filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == BonusVerifyStatus.Normal));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.AuditStatus, bonusVerifyStatus.Value));
                }
            }
            if (dataStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DataStatus, dataStatus.Value));
                filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == BonusVerifyStatus.Normal || x.AuditStatus == BonusVerifyStatus.Verified));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (bonusAsyncStatus.HasValue)
            {
                //filterList.Add(Filter.Eq(x => x.BonusAsyncStatus, (Mc.ClientUser.Enum.BonusAsyncStatus)bonusAsyncStatus.Value));
                if (bonusAsyncStatus.Value == (int)BonusAsyncStatus.None)
                {
                    filterList.Add(Filter.Where(x => x.BonusAsyncStatus == null || x.BonusAsyncStatus == BonusAsyncStatus.None));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.BonusAsyncStatus, (Mc.ClientUser.Enum.BonusAsyncStatus)bonusAsyncStatus.Value));
                }
            }
            //if (!string.IsNullOrEmpty(cardID))
            //{
            //    filterList.Add(Filter.Eq(x => x.CardID, cardID));
            //}
            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    filterList.Add(Filter.Eq(x => x.ActionName.Contains(keyword) || x.Desc.Contains(keyword) || x.UserRightTypeName.Contains(keyword) || x.RefName.Contains(keyword)));
            //}
            //filterList.Add(Filter.Gte(x => x.CreateTime, Convert.ToDateTime("2017-6-1 00:00:00")));
            var filter = Filter.And(filterList);
            return filter;
        }

        public new Task InsertAsync(BonusHistoryUser entity, WriteConcern writeConcern = null)
        {
            if (entity.BonusAction == Enum.BonusAction.Activity_Redu_Return || entity.BonusAction == Enum.BonusAction.FullGift_Redu_Return || entity.BonusAction == Enum.BonusAction.Product_Redu_Return || entity.BonusAction == Enum.BonusAction.Cost_Return || entity.BonusAction == Enum.BonusAction.FullGift_Return)
            {
                entity.IsReturnBonus = true;
            }
            return base.InsertAsync(entity, writeConcern);
        }

        public FilterDefinition<BonusHistoryUser> GetFilterByRefreshData(long? id = null)
        {
            List<FilterDefinition<BonusHistoryUser>> filterList = new List<FilterDefinition<BonusHistoryUser>>();

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            filterList.Add(Filter.Gte(x => x.CreateTime, Convert.ToDateTime("2017-6-1 00:00:00")));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<long> GetCountByRefreshData()
        {
            var filter = GetFilterByRefreshData();
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 积分变更记录后台导出
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="bonusType"></param>
        /// <param name="refID"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="id"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusHistoryUser>> GetListrExcel(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null, long? id = null, int pageSize = 10000)
        {
            var filter = GetFilter(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID: refID, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bonusVerifyStatus,bonusAsyncStatus: bonusAsyncStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, id: id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

        /// <summary>
        /// 用户积分历史列表（pager）接口使用
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusHistoryUser>> GetListByInterface(long mallID, long mallCardID, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterByInterface(mallID,mallCardID, bonusStartTime, bonusEndTime);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<BonusHistoryUser> GetFilterByInterface(long mallID,long mallCardID, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null)
        {
            List<FilterDefinition<BonusHistoryUser>> filterList = new List<FilterDefinition<BonusHistoryUser>>();

            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.MallCardID, mallCardID));
            if (bonusStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.BonusTime, bonusStartTime.Value));
            }
            if (bonusEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.BonusTime, bonusEndTime.Value));
            }

            filterList.Add(Filter.Ne(x => x.Bonus, 0));
            var filter = Filter.And(filterList);
            return filter;
        }


        #region 开放平台新增 【积分变动查询支持分页接口】。

        public async Task<List<BonusHistoryUser>> GetListWebForOpen(long mallId = 0, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterForOpen(mallId, bonusStartTime, bonusEndTime, createStartTime, createEndTime, id);

           /* var projection = Projection
                .Include(t => t.MallID)
                .Include(t => t.Mobile)
                .Include(t => t.BonusTime)
                .Include(t => t.CardNo)
                .Include(t => t.BonusAction)
                .Include(t => t.Bonus)
                .Include(t => t.CardNo);*/

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

        public async Task<long> GetCountWebForOpen(long mallId = 0, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterForOpen(mallId, bonusStartTime, bonusEndTime, createStartTime, createEndTime, id);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<BonusHistoryUser> GetFilterForOpen(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null)
        {
            List<FilterDefinition<BonusHistoryUser>> filterList = new List<FilterDefinition<BonusHistoryUser>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            bool hasBonusRange = bonusStartTime.HasValue && bonusEndTime.HasValue;
            bool hasCreateRange = createStartTime.HasValue && createEndTime.HasValue;
            // 为保护数据库，如果创建时间和积分时间都没有录入时，默认查询当天数据
            if (!hasBonusRange && !hasCreateRange)
            {
                bonusStartTime = DateTime.Today;
                bonusEndTime= DateTime.Today.AddDays(1);
            }

            if (bonusStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.BonusTime, bonusStartTime.Value));
            }
            if (bonusEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.BonusTime, bonusEndTime.Value));
            }

            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        #endregion


    }
}
