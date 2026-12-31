
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.ClientUser.Enum;
#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Nest;

namespace Mc.ClientUser.ESRepository
{
    public class BonusHistoryUserRepo_ES : ClientUserBaseRepository_ES<BonusHistoryUser, long>
    {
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
        public async Task<Tuple<List<BonusHistoryUser>,long>> GetList(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Mall.Enum.Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus=null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null,DataStatus? dataStatus=null, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetQueryContainer(mallId, bonusStartTime, bonusEndTime, status, bonusType,refID,mobile,cardNo,bonusVerifyStatus,bonusAsyncStatus,createStartTime,createEndTime,dataStatus:dataStatus);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<BonusHistoryUser>, long>(data.Item2, data.Item1);
        }

        public async Task<Tuple<List<BonusHistoryUser>, long>> GetListExport(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Mall.Enum.Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus = null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null, int pageSize = 0,long? id=null)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID, mobile, cardNo,bonusVerifyStatus,bonusAsyncStatus,createStartTime,createEndTime,dataStatus, id);
            }
            else
            {
                filter = GetQueryContainer(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID, mobile, cardNo, bonusVerifyStatus,bonusAsyncStatus,createStartTime,createEndTime, dataStatus, null);
            }
            //var filter = GetQueryContainer(mallId, bonusStartTime, bonusEndTime, status, bonusType, refID, mobile, cardNo);

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<BonusHistoryUser>, long>(data.Item2, data.Item1);
        }

        public QueryContainer GetQueryContainer(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, Mall.Enum.Status? status = null, int? bonusType = null, string refID = "", string mobile = "", string cardNo = "", BonusVerifyStatus? bonusVerifyStatus=null, int? bonusAsyncStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, DataStatus? dataStatus = null, long? id=null)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallId.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.MallID), Value = mallId.Value });
            }

            if (bonusStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(BonusHistoryUser.BonusTime), GreaterThanOrEqualTo = bonusStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (bonusEndTime.HasValue)
            {
                var endtime = bonusEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(BonusHistoryUser.BonusTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.Status), Value = status.Value });
            }

            if (bonusType.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusAction), Value = (Mc.ClientUser.Enum.BonusAction)bonusType.Value });
            }
            if (!string.IsNullOrEmpty(refID))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.RefID) + _keyword, Value = refID });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.Mobile) + _keyword, Value = mobile });
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.CardNo) + _keyword, Value = cardNo });
            }

            if (createStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(BonusHistoryUser.CreateTime), GreaterThanOrEqualTo = createStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (createEndTime.HasValue)
            {
                var endtime = createEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(BonusHistoryUser.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == Enum.BonusVerifyStatus.Normal)
                {
                    QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(BonusHistoryUser.AuditStatus) });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusVerifyStatus), Value = bonusVerifyStatus.Value });
                    QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = null });
                    QueryContainer sq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = Enum.BonusVerifyStatus.Normal });
                    //!existsq为不存在AuditStatus字段的数据
                    QueryContainer msq = mq || sq || !existsq;
                    allQuery = allQuery && msq;
                }
                else
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = bonusVerifyStatus.Value });
                }
            }
            if (dataStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.DataStatus), Value = dataStatus.Value });

                QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(BonusHistoryUser.AuditStatus) });
                QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = null });
                QueryContainer sq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = Mc.ClientUser.Enum.BonusVerifyStatus.Normal });
                QueryContainer dq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.AuditStatus), Value = Mc.ClientUser.Enum.BonusVerifyStatus.Verified });
                //!existsq为不存在AuditStatus字段的数据
                QueryContainer msq = mq || sq || dq || !existsq;
                allQuery = allQuery && msq;
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(BonusHistoryUser.ID), LessThan = id.Value.ToString() });
            }
            if (bonusAsyncStatus.HasValue)
            {
                if (bonusAsyncStatus.Value == (int)Enum.BonusAsyncStatus.None)
                {
                    QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(BonusHistoryUser.BonusAsyncStatus) });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusVerifyStatus), Value = bonusVerifyStatus.Value });
                    QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusAsyncStatus), Value = null });
                    QueryContainer sq = new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusAsyncStatus), Value = Enum.BonusAsyncStatus.None });
                    //!existsq为不存在AuditStatus字段的数据
                    QueryContainer msq = mq || sq || !existsq;
                    allQuery = allQuery && msq;
                }
                else
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(BonusHistoryUser.BonusAsyncStatus), Value = (Mc.ClientUser.Enum.BonusAsyncStatus)bonusAsyncStatus.Value });
                }
            }

            return allQuery;
        }
    }
}
