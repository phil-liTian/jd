#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using System.Reflection;
using Nest;

namespace Mc.ClientUser.Repository
{
    public class CsTicketBonusRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<CsTicketBonus, long>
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
        public async Task<List<CsTicketBonus>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern,payType,consumePayList, null);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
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
        public async Task<Tuple<List<CsTicketBonus>, long>> GetTupleList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode,bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern, payType, consumePayList, null);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);

            return new Tuple<List<CsTicketBonus>, long>(list, count);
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
        public async Task<long> GetCount(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList)
        {
            var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern, payType, consumePayList, null);

            long count = await CountAsync(filter);
            return count;
        }
        public async Task<List<CsTicketBonus>> GetListExport(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, int pageSize, long? id)
        {
            FilterDefinition<CsTicketBonus> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern, payType, consumePayList, id.Value);
            }
            else
            {
                filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode,isAIReceiptDiscern, payType, consumePayList, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);

            return list;

        }

        private FilterDefinition<CsTicketBonus> GetFilter(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, bool? isAIReceiptDiscern, Enum.PayType? payType, List<Enum.PayType> consumePayList, long? id)
        {
            List<FilterDefinition<CsTicketBonus>> filterList = new List<FilterDefinition<CsTicketBonus>>();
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
            if (isAIReceiptDiscern.HasValue)
            {
                if (isAIReceiptDiscern.Value)
                {
                    filterList.Add(Filter.Eq(x => x.IsReceiptDiscern, true));
                }
                else
                {
                    filterList.Add(Filter.Ne(x => x.IsReceiptDiscern, true));
                }
            }
            if (payType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PayType, payType.Value));
            }
            if (consumePayList?.Count>0)
            {
                filterList.Add(Filter.Where(x => x.ConsumePayList.Any(t=>consumePayList.Contains(t.PayType))));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            var filter = Filter.And(filterList);

            return filter;
        }



        public async Task<long> GetCountByMallId(long mallId, long? shopID, string serialNo = "", long userID = 0, double? amount = null, DateTime? tradeTime = null)
        {
            List<FilterDefinition<CsTicketBonus>> filterList = new List<FilterDefinition<CsTicketBonus>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallId));
            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (!string.IsNullOrWhiteSpace(serialNo))
            {
                filterList.Add(Filter.Eq(x => x.SerialNo, serialNo));
            }
            if (userID != 0)
            {
                filterList.Add(Filter.Eq(x => x.UID, userID));
            }
            if (amount.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Amount, amount.Value));
            }
            if (tradeTime.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.TradeTime, tradeTime.Value));
            }
            var filter = Filter.And(filterList);

            return await CountAsync(filter);
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CsTicketBonus>> GetListForMg(long mallID, long approveId, string cardno, string mobile, long? id = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterForMg(mallID, approveId, cardno, mobile, id);
            
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            
            return list;
        }
        private FilterDefinition<CsTicketBonus> GetFilterForMg(long mallID, long approveId, string cardno, string mobile, long? id = null)
        {
            List<FilterDefinition<CsTicketBonus>> filterList = new List<FilterDefinition<CsTicketBonus>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ApproverID, approveId));

            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 查询同店铺同流水号最近一笔已审核记录(同小票历史)
        /// </summary>
        public async Task<CsTicketBonus> GetSameReceiptAsync(long mallID, long shopID, string serialNo)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.MallID, mallID),
                Filter.Eq(x => x.ShopID, shopID),
                Filter.Eq(x => x.SerialNo, serialNo),
                Filter.Eq(x => x.Status, PosTicketBonusStatus.Approved));
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), 1, 0);
            return list != null && list.Count > 0 ? list[0] : null;
        }
    }
}
