using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Common;
using Mc.CardVoucher.Repository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.Coupon
{
    /// <summary>
    /// 券表 - es - 异步仓储
    /// </summary>
    public class CardVoucherInfoRepository_ES : CardVoucherBaseRepositoryAsync_ES<CardVoucherInfo, long>
    {
        /// <summary>
        /// 删除指定ID的券数据文档
        /// </summary>
        /// <param name="couponID"></param>
        /// <returns></returns>
        public async Task DeleteByID(long couponID)
        {
            await base.client.DeleteAsync(new Nest.DocumentPath<CardVoucherInfo>(couponID));
        }


        #region 获取即将过期的券【券过期推送服务使用】

        /// <summary>
        /// 获取即将过期的券【券过期服务使用】
        /// </summary>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="pageSize">数量</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetExpiredCouponAll(DateTime overdueTime, List<int> tplst, long mallID, long id = 0)
        {
            List<QueryContainer> queryList = new List<QueryContainer>();

            queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });
            queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = State.Normal });
            queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = ReceiveState.Receive });

            //QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });
            //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = State.Normal });
            //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = ReceiveState.Receive });

            GetUseStateFilter(queryList, UseCouponState.Normal);

            //过期时间
            queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = overdueTime.ToUniversalTime().ToString(_dateTimeFormat) });
            queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = overdueTime.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });
            //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = overdueTime.ToUniversalTime().ToString(_dateTimeFormat) });
            //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = overdueTime.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });

            #region 券类别
            QueryContainer typeQuery = null;
            foreach (var type in tplst)
            {
                typeQuery = typeQuery || new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = type });
            }
            if (typeQuery != null)
            {
                queryList.Add(typeQuery);
                //allQuery = allQuery && typeQuery;
            }
            #endregion

            //ID分页
            queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = id.ToString() });
            //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = id.ToString() });

            BoolQuery boolQuery = new BoolQuery();
            boolQuery.Filter = queryList;

            //includes
            SourceFilterDescriptor<CardVoucherInfo> sourceFilter = new SourceFilterDescriptor<CardVoucherInfo>();
            sourceFilter.Includes(ic => ic.Fields(fd => fd.ID, fd => fd.UserID, fd => fd.Name, fd => fd.EnableTime, fd => fd.OverdueTime, fd => fd.Type));

            var data = await base.GetListAsync(filterFunc: x => boolQuery, includeFieldFunc: sc => sourceFilter, limit: 10000, sortExp: p => p.ID, sortType: SortOrder.Ascending, trackTotalHits: false);
            return data.Item2;
        }

        #endregion

        #region 券表通用的使用状态查询条件拼接
        /// <summary>
        /// 券表通用的使用状态查询条件拼接
        /// </summary>
        /// <param name="allQuery">全部查询条件</param>
        /// <param name="useState">券使用状态</param>
        /// <returns></returns>
        private void GetUseStateFilter(List<QueryContainer> queryList, UseCouponState useState)
        {
            CardVoucherInfoEsUtil.GetUseStateFilter(queryList, useState, _dateTimeFormat);
        }
        #endregion
    }
}
