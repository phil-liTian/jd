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
using Mc.ClientUser.BaseRepository.ElasticSearch;
using Nest;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;

namespace Mc.ClientUser.ESRepository
{
    public class PosTicketBonusRepo_ES : ClientUserBaseRepository_ES<PosTicketBonus, long>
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
        public async Task<Tuple<List<PosTicketBonus>, long>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode,string approver, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageIndex = 1, int pageSize = 10)
        {
            //var filter = GetFilter(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, null);
            var filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isInvoiceAutomaticPass,receiptActionStatus,receiptSampleReVerifyStatus,null);
            //QueryContainer filter = new QueryContainer();
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.CreateTime, sortType: (status.HasValue && status == PosTicketBonusStatus.WaitApprove?SortOrder.Ascending:SortOrder.Descending));
            //var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);
            
            return new Tuple<List<PosTicketBonus>, long>(data.Item2, data.Item1);
        }

        public async Task<Tuple<List<PosTicketBonus>, long>> GetListExport(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, int pageSize, long? id)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver,isInvoiceAutomaticPass, receiptActionStatus,receiptSampleReVerifyStatus,id);
            } else
            {
                filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, approver, isInvoiceAutomaticPass, receiptActionStatus, receiptSampleReVerifyStatus, null);
            }
            //var filter = GetQueryContainer(mallID, cardno, mobile, applytimeStart, applytimeEnd, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode);

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.CreateTime, sortType: SortOrder.Descending);

            return new Tuple<List<PosTicketBonus>, long>(data.Item2, data.Item1);
        }

        private QueryContainer GetQueryContainer(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, DateTime? tradetimestart, DateTime? tradetimeend, DateTime? approvedtimestart, DateTime? approvedtimeend, PosTicketBonusStatus? status, int? verifyErrCode, string approver, bool? isInvoiceAutomaticPass, ReceiptActionStatus? receiptActionStatus, ReceiptSampleReVerifyStatus? receiptSampleReVerifyStatus, long? id)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.MallID), Value = mallID.Value });
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.CardNo) + _keyword, Value = cardno });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.Mobile) + _keyword, Value = mobile });
            }
            if (applytimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.CreateTime), GreaterThanOrEqualTo = applytimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (tradetimestart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.TradeTime), GreaterThanOrEqualTo = tradetimestart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (tradetimeend.HasValue)
            {
                var endtime = tradetimeend.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.TradeTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (approvedtimestart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.ApprovedTime), GreaterThanOrEqualTo = approvedtimestart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (approvedtimeend.HasValue)
            {
                var endtime = approvedtimeend.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.ApprovedTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.Status), Value = status.Value });
            }
            if (verifyErrCode.HasValue)
            {
                if (verifyErrCode.Value == 7)
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.VerifyErrCode), Value = verifyErrCode.Value });
                }
                else
                {
                    var q = new QueryContainer(new TermQuery() { Field = nameof(CsTicketBonus.VerifyErrCode), Value = 7 });
                    allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });
                }
            }
            if (!string.IsNullOrEmpty(approver))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.Approver) + _keyword, Value = approver });
            }
            if (isInvoiceAutomaticPass.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.IsInvoiceAutomaticPass), Value = isInvoiceAutomaticPass.Value });
            }
            if (receiptActionStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.ReceiptActionStatus), Value = receiptActionStatus.Value });
            }
            if (receiptSampleReVerifyStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.ReceiptSampleReVerifyStatus), Value = receiptSampleReVerifyStatus.Value });
            }

            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(PosTicketBonus.ID), LessThan =id.Value.ToString() });
            }

            allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { new QueryContainer(new TermQuery() { Field = nameof(PosTicketBonus.DelStatus), Value = Mc.Mall.Enum.Status.Deleted }) } });

            return allQuery;
        }
    }
}
