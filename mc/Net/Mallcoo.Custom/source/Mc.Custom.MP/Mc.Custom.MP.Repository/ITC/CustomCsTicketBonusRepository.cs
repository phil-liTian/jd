using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.ITC;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.ITC
{
    public class CustomCsTicketBonusRepository : CustomBaseRepository_Mongo<CustomCsTicketBonus, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CustomCsTicketBonusRepository() : base()
        {

        }
        #endregion

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CustomCsTicketBonus>, long>> GetTupleList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails, string ActivityName, long? unionNo, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode, Giftdetails, ActivityName, unionNo);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var count = await CountAsync(filter);

            return new Tuple<List<CustomCsTicketBonus>, long>(list, count);
        }
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CustomCsTicketBonus>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails, string ActivityName, long? unionNo)
        {
            var baseFilter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode, Giftdetails, ActivityName, unionNo);

            const int batchSize = 1000;
            var result = new List<CustomCsTicketBonus>();
            long? lastId = null;

            while (true)
            {
                var cursorFilter = lastId.HasValue
                    ? Filter.And(baseFilter, Filter.Lt(x => x.ID, lastId.Value))
                    : baseFilter;

                var batch = await GetListAsync(cursorFilter, null, Sort.Descending(x => x.ID), batchSize, 0);
                if (batch == null || batch.Count == 0) break;

                result.AddRange(batch);
                if (batch.Count < batchSize) break;

                lastId = batch[batch.Count - 1].ID;
            }

            return result;
        }

        private FilterDefinition<CustomCsTicketBonus> GetFilter(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails, string ActivityName, long? unionNo)
        {
            List<FilterDefinition<CustomCsTicketBonus>> filterList = new List<FilterDefinition<CustomCsTicketBonus>>();
            if (unionNo.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UnionNo == unionNo.Value));
            }
            if (!string.IsNullOrEmpty(ActivityName))
            {
                filterList.Add(Filter.Where(x => x.ActivityName.Contains(ActivityName)));
            }
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.ApprovedTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApprovedTime, endtime));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }

            if (verifyErrCode.HasValue)
            {
                if (verifyErrCode.Value == 7)
                {
                    filterList.Add(Filter.Eq(x => x.VerifyErrCode, verifyErrCode.Value));
                }
                else
                {
                    filterList.Add(Filter.Ne(x => x.VerifyErrCode, 7));
                }
            }
            if (!string.IsNullOrEmpty(Giftdetails))
            {
                filterList.Add(Filter.Where(x => x.RedeemGifts.Contains(Giftdetails)));
            }
            var filter = Filter.And(filterList);

            return filter;
        }

        public async Task<List<CustomCsTicketBonus>> GetByCsTicketBonusIncNo(long UnionNo, long MallID)
        {
            return await GetListAsync(Filter.And(Filter.Eq(x => x.UnionNo, UnionNo), Filter.Eq(x => x.MallID, MallID)));
        }
    }

    /// <summary>
    /// 日志
    /// </summary>
    public class CustomCsTicketBonusLogReRepository : CustomBaseRepository_Mongo<CustomCsTicketBonusLog, long>
    {
        /// <summary>
        /// 批量新增日志
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="log"></param>
        public async Task BatchInsert(List<long> ids, CustomCsTicketBonusLog log) {

            List<CustomCsTicketBonusLog> insertData =new List<CustomCsTicketBonusLog>();
            foreach (var item in ids)
            {
                insertData.Add(new CustomCsTicketBonusLog(log.MallID,item, log.OperatorId,log.Operator,log.OperationDesc,log.ThirdLog));
            }
            await InsertBatchAsync(insertData);
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CustomCsTicketBonusLog>> GetList(long mallId,long refId)
        {
            var list = await GetListAsync(Filter.Where(x => x.MallID == mallId & x.RefID == refId), null, Sort.Ascending(x => x.ID));

            return list;
        }
    }
}
