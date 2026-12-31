using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券表 - es - 异步仓储
    /// </summary>
    public class CardVoucherInfoRepository_ES : CardVoucherBaseRepositoryAsync_ES<CardVoucherInfo, long>
    {

        ///// <summary>
        ///// 获取券发放统计明细 - 分页
        ///// </summary>
        ///// <param name="mallID">发放商场ID</param>
        ///// <param name="shopID">发放商户ID</param>
        ///// <param name="cvrID">券模板ID</param>
        ///// <param name="sendType">发放类别</param>
        ///// <param name="startTime">发放间隔开始时间</param>
        ///// <param name="endTime">发放间隔结束时间</param>
        ///// <param name="pageSize"></param>
        ///// <param name="pageIndex"></param>
        ///// <returns></returns>
        //public async Task<List<CardVoucherInfo>> GetDetailSendList(long mallID, long shopID, long cvrID, OperationMethod sendType, DateTime? startTime, DateTime? endTime
        //    , int pageSize, int pageIndex)
        //{
        //    QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.SendShopID), Value = shopID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.SendType), Value = sendType })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherRule.CVRID), Value = cvrID });

        //    #region 指定时间间隔
        //    if (startTime.HasValue && endTime.HasValue)
        //    {
        //        allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = startTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
        //        allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), LessThanOrEqualTo = endTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
        //    }
        //    #endregion

        //    int skipCount = (pageIndex - 1) * pageSize;
        //    var resultTup = await base.GetListAsync(filterFunc: x => allQuery, limit: pageSize, skip: skipCount, sortExp: x => x.CreateTime, sortType: SortOrder.Descending);
        //    return resultTup.Item2;
        //}

        ///// <summary>
        ///// 获取已核销券列表 - 分页
        ///// </summary>
        ///// <param name="mallID">核销商场ID</param>
        ///// <param name="shopID">核销商户ID</param>
        ///// <param name="veriType">核销类别</param>
        ///// <param name="cvrID">券模板ID</param>
        ///// <param name="vcode">券码</param>
        ///// <param name="startTime">时间段-开始时间</param>
        ///// <param name="endTime">时间段-结束时间</param>
        ///// <param name="pageSize">每页条数</param>
        ///// <param name="pageIndex">当前页码</param>
        ///// <returns></returns>
        //public async Task<List<CardVoucherInfo>> GetUseDetailList(long mallID, long shopID, VerificationType veriType, long cvrID
        //    , string vcode, DateTime? startTime, DateTime? endTime, int pageSize, int pageIndex)
        //{
        //    QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = mallID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = shopID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = veriType })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Used });

        //    #region 按指定券模板ID查询
        //    if (cvrID > 0)
        //    {
        //        allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherRule.CVRID), Value = cvrID });
        //    }
        //    #endregion
        //    #region 指定券码精确查询
        //    if (!string.IsNullOrWhiteSpace(vcode))
        //    {
        //        allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode), Value = vcode.Trim() });
        //    }
        //    #endregion
        //    #region 指定核销时间间隔
        //    if (startTime.HasValue && endTime.HasValue)
        //    {
        //        allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = startTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
        //        allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = endTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
        //    }
        //    #endregion

        //    int skipCount = (pageIndex - 1) * pageSize;
        //    var resultTup = await base.GetListAsync(filterFunc: x => allQuery, limit: pageSize, skip: skipCount, sortExp: x => x.OperatorTime, sortType: SortOrder.Descending);
        //    return resultTup.Item2;
        //}

        public async Task<CardVoucherInfo> GetByID(long id)
        {
            return await GetAsync(id);
        }
    }
}
