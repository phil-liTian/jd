using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class OcrDiscernResultDetailRepo : MallBaseOcrRepository_Mongo<OcrDiscernResultDetail, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OcrDiscernResultDetail>> GetList(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus, int SortType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, null);
            var list = await GetListAsync(filter, null, GetSort(SortType), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }
        private SortDefinition<OcrDiscernResultDetail> GetSort(int SortType)
        {
            SortDefinitionBuilder<OcrDiscernResultDetail> sort = new SortDefinitionBuilder<OcrDiscernResultDetail>();
            switch (SortType)
            {
                case 1:
                    return sort.Descending(x => x.ApplyTime);
                case 2:
                    return sort.Ascending(x => x.ApplyTime);
                case 3:
                    return sort.Descending(x => x.WholeConfidence);
                case 4:
                    return sort.Ascending(x => x.WholeConfidence);
                case 5:
                    return sort.Ascending(x => x.ShopID).Descending(x => x.ApplyTime);
                default:
                    return sort.Descending(x => x.ApplyTime);
            }
        }
        /// <summary>
        /// 获取导出列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OcrDiscernResultDetail>> GetExportList(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus, int pageSize, long? id)
        {
            var filter = GetFilter(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus)
        {
            var filter = GetFilter(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, null);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        private FilterDefinition<OcrDiscernResultDetail> GetFilter(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus, long? id)
        {
            List<FilterDefinition<OcrDiscernResultDetail>> filterList = new List<FilterDefinition<OcrDiscernResultDetail>>();
            if (MallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, MallID.Value));
            }
            if (ShopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, ShopID.Value));
            }
            if (ApplyTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApplyTime, ApplyTimeStart.Value));
            }
            if (ApplyTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ApplyTime, ApplyTimeEnd.Value));
            }
            if (AuditStatus > -3)
            {
                filterList.Add(Filter.Eq(x => x.AuditStatus, (PosTicketBonusStatus)AuditStatus));
            }
            if (ReplyType > 0)
            {
                filterList.Add(Filter.Eq(x => x.RVReplyMaxType, (RVReplyMaxType)ReplyType));
            }
            if (OcrShopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.OcrShopID, OcrShopID.Value));
            }
            if (MinWholeConfidence.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.WholeConfidence, MinWholeConfidence.Value));
            }
            if (MaxWholeConfidence.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.WholeConfidence, MaxWholeConfidence.Value));
            }
            if (OcrFourResult > 0)
            {
                if (OcrFourResult == 1)
                {
                    filterList.Add(Filter.Eq(x => x.OcrShopResultType, OcrResultType.Equal));
                    filterList.Add(Filter.Eq(x => x.OcrAmountResultType, OcrResultType.Equal));
                    filterList.Add(Filter.Eq(x => x.OcrTradeDateResultType, OcrResultType.Equal));
                    filterList.Add(Filter.Eq(x => x.OcrTradeTimeResultType, OcrResultType.Equal));
                }
                if (OcrFourResult == 2)
                {
                    var OcrFourFilterList = new List<FilterDefinition<OcrDiscernResultDetail>>();
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrShopResultType, OcrResultType.Unequal));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrAmountResultType, OcrResultType.Unequal));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrTradeDateResultType, OcrResultType.Unequal));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrTradeTimeResultType, OcrResultType.Unequal));
                    filterList.Add(Filter.Or(OcrFourFilterList));
                }
                if (OcrFourResult == 3)
                {
                    var OcrFourFilterList = new List<FilterDefinition<OcrDiscernResultDetail>>();
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrShopOutputType, OcrOutputType.Invalid));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrAmountOutputType, OcrOutputType.Invalid));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrTradeDateOutputType, OcrOutputType.Invalid));
                    OcrFourFilterList.Add(Filter.Eq(x => x.OcrTradeTimeOutputType, OcrOutputType.Invalid));
                    filterList.Add(Filter.Or(OcrFourFilterList));
                }
            }
            if (OcrShopIDResult > 0)
            {
                if (OcrShopIDResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrShopResultType, OcrResultType.Equal));
                if (OcrShopIDResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrShopResultType, OcrResultType.Unequal));
                if (OcrShopIDResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrShopOutputType, OcrOutputType.Invalid));
            }
            if (OcrAmountResult > 0)
            {
                if (OcrAmountResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrAmountResultType, OcrResultType.Equal));
                if (OcrAmountResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrAmountResultType, OcrResultType.Unequal));
                if (OcrAmountResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrAmountOutputType, OcrOutputType.Invalid));
            }
            if (OcrReplyTypeResult > 0)
            {
                if (OcrReplyTypeResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrReplyResultType, OcrReplyResultType.ReplyOcrSign));
                if (OcrReplyTypeResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrReplyResultType, OcrReplyResultType.ReplyOcrNotSign));
                if (OcrReplyTypeResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrReplyResultType, OcrReplyResultType.NotReplyOcrSign));
                if (OcrReplyTypeResult == 4)
                    filterList.Add(Filter.Eq(x => x.OcrReplyResultType, OcrReplyResultType.NotReplyOcrNotSign));
            }
            if (OcrTradeTimeResult > 0)
            {
                if (OcrTradeTimeResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrTradeTimeResultType, OcrResultType.Equal));
                if (OcrTradeTimeResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrTradeTimeResultType, OcrResultType.Unequal));
                if (OcrTradeTimeResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrTradeTimeOutputType, OcrOutputType.Invalid));
            }
            if (OcrTradeDateResult > 0)
            {
                if (OcrTradeDateResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrTradeDateResultType, OcrResultType.Equal));
                if (OcrTradeDateResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrTradeDateResultType, OcrResultType.Unequal));
                if (OcrTradeDateResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrTradeDateOutputType, OcrOutputType.Invalid));
            }
            if (OcrSerialNoResult > 0)
            {
                if (OcrSerialNoResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrSerialNoResultType, OcrResultType.Equal));
                if (OcrSerialNoResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrSerialNoResultType, OcrResultType.Unequal));
                if (OcrSerialNoResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrSerialNoOutputType, OcrOutputType.Invalid));
            }
            if (OcrHasMallResult > 0)
            {
                if (OcrHasMallResult == 1)
                    filterList.Add(Filter.Eq(x => x.OcrHasMallResultType, OcrHasMallResultType.NotMallOcrSign));
                if (OcrHasMallResult == 2)
                    filterList.Add(Filter.Eq(x => x.OcrHasMallResultType, OcrHasMallResultType.NotMallOcrNotSign));
                if (OcrHasMallResult == 3)
                    filterList.Add(Filter.Eq(x => x.OcrHasMallResultType, OcrHasMallResultType.MallOcrSign));
                if (OcrHasMallResult == 4)
                    filterList.Add(Filter.Eq(x => x.OcrHasMallResultType, OcrHasMallResultType.MallOcrNotSign));
            }
            if (OcrStopTypeResult > 0)
            {
                filterList.Add(Filter.Where(x => x.StopTypes.Contains(OcrStopTypeResult)));
            }
            if (AuditType > 0)
            {
                filterList.Add(Filter.Eq(x => x.AuditType, AuditType));
            }
            if (PosTicketBonusID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PosTicketBonusID, PosTicketBonusID.Value));
            }
            if (ReVerifyStatus.HasValue)
            {
                if (ReVerifyStatus == 0)
                {
                    var ReVerifyFilterList = new List<FilterDefinition<OcrDiscernResultDetail>>();
                    ReVerifyFilterList.Add(Filter.Eq(x => x.ReVerifyStatus, Enum.OcrTemplate.ReVerifyStatus.Right));
                    ReVerifyFilterList.Add(Filter.Eq(x => x.ReVerifyStatus, Enum.OcrTemplate.ReVerifyStatus.Error));
                    filterList.Add(Filter.Or(ReVerifyFilterList));
                }
                if (ReVerifyStatus > 0)
                    filterList.Add(Filter.Eq(x => x.ReVerifyStatus, (ReVerifyStatus)ReVerifyStatus));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Mc.Mall.Enum.Status.Deleted));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
