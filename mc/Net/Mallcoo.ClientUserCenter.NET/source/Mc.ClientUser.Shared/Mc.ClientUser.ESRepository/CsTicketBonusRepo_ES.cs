#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;
using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.Mall.Enum;
using System.IO;

namespace Mc.ClientUser.ESRepository
{
    public class CsTicketBonusRepo_ES : ClientUserBaseRepository_ES<CsTicketBonus, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CsTicketBonus>, long>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern,payType,consumePayList,null);
            //QueryContainer filter = new QueryContainer();
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<CsTicketBonus>, long>(data.Item2, data.Item1);
        }
        public async Task<Tuple<List<CsTicketBonus>, long>> GetListExport(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, int pageSize, long? id)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern,payType,consumePayList,id);
            }
            else
            {
                filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd,status, verifyErrCode,isAIReceiptDiscern,payType,consumePayList, null);
            }
            //var filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode);

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<CsTicketBonus>, long>(data.Item2, data.Item1);
        }

        private QueryContainer GetQueryContainer(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, long? id)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.MallID), Value = mallID.Value });
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.CardNo) + _keyword, Value = cardno });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.Mobile) + _keyword, Value = mobile });
            }
            if (applytimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CsTicketBonus.ApprovedTime), GreaterThanOrEqualTo = applytimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CsTicketBonus.ApprovedTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.Status), Value = status.Value });
            }

            if (verifyErrCode.HasValue)
            {
                if (verifyErrCode.Value == 7)
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.VerifyErrCode), Value = verifyErrCode.Value });
                }
                else
                {
                    var q = new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.VerifyErrCode), Value = 7 });
                    allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });
                }
            }
            if (isAIReceiptDiscern.HasValue)
            {
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.IsReceiptDiscern), Value = isAIReceiptDiscern.Value });
                if (isAIReceiptDiscern.Value)
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.IsReceiptDiscern), Value = true });
                }
                else
                {
                    var q = new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.IsReceiptDiscern), Value = true });
                    allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });
                }
            }
            if (payType.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.PayType), Value = payType.Value });
            }
            if (consumePayList?.Count > 0)
            {
                allQuery = allQuery && new QueryContainerDescriptor<CsTicketBonus>().Terms(t => t.Field(n => n.ConsumePayList.Select(x=>x.PayType)).Terms(consumePayList));
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CsTicketBonus.ID), LessThan = id.Value.ToString() });
            }
            return allQuery;
        }
    }
}
