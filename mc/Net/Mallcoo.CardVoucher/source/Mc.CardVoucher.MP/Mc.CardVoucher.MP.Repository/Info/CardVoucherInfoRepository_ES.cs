using Elasticsearch.Net;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Common;
using Mc.CardVoucher.Repository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券-es-异步仓储
    /// </summary>
    public class CardVoucherInfoRepositoryAsync_ES : CardVoucherBaseRepositoryAsync_ES<CardVoucherInfo, long>
    {

        #region 券核销分页查询[后台]

        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetMPVerificationPageList(VoucherDetailsListView param)
        {
            return await GetPageList(param);
        }
        #endregion

        #region 分页查询[后台]-页码分页
        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetPageList(VoucherDetailsListView param)
        {
            //取得查询条件
            var filter = GetSelectWhere(param);

            //跳过的数量
            int skip = (param.PageIndex - 1) * param.PageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: param.PageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(data.Item2), data.Item1);
        }
        #endregion


        #region 分页查询[后台]-无页码分页（上一页下一页）
        /// <summary>
        /// 分页查询[后台]
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetPageWithOutPageNumber(VoucherDetailsListViewNoNumber param)
        {
            //取得查询条件
            var filter = GetSelectWhere(param);

            //获取当前条件下的总数量
            long sumCount = await GetPageWithOutPageNumberSumCount(filter);
            if (sumCount <= 0)
            {
                return new Tuple<List<CardVoucherInfo>, long>(new List<CardVoucherInfo>(), 0);
            }

            //分页
            Tuple<QueryContainer, SortOrder> pageTup = GetPageWhere(param, filter);

            var data = await base.GetListAsync(filterFunc: x => pageTup.Item1, limit: param.PageSize, sortExp: p => p.ID, sortType: pageTup.Item2, trackTotalHits: false);
            List<CardVoucherInfo> couponList = new List<CardVoucherInfo>(data.Item2);
            if (pageTup.Item2 == SortOrder.Ascending) //重新按照倒序排列
            {
                couponList.Reverse();
            }

            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(couponList), sumCount);
        }

        /// <summary>
        /// 获取无页码分页的总数据量
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<long> GetPageWithOutPageNumberSumCount(QueryContainer filter)
        {
            Tuple<long, List<CardVoucherInfo>> couponTup = await base.GetListAsync(filterFunc: x => filter, limit: 1);
            return couponTup.Item1;
        }

        /// <summary>
        /// 获取分页处理
        /// </summary>
        /// <param name="param"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        private Tuple<QueryContainer, SortOrder> GetPageWhere(VoucherDetailsListViewNoNumber param, QueryContainer filter)
        {
            SortOrder sortType = SortOrder.Descending;
            switch (param.PageType)
            {
                //首页
                case ContractModel.PageType.HomePage:
                    sortType = SortOrder.Descending;
                    break;
                //上一页
                case ContractModel.PageType.PrevPage:
                    sortType = SortOrder.Ascending;
                    filter = filter && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = param.PageID.ToString() });
                    break;
                case ContractModel.PageType.NextPage:
                    sortType = SortOrder.Descending;
                    filter = filter && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), LessThan = param.PageID.ToString() });
                    break;
                case ContractModel.PageType.EndPage:
                    sortType = SortOrder.Ascending;
                    break;
            }

            return new Tuple<QueryContainer, SortOrder>(filter, sortType);
        }
        #endregion

        #region 券明细列表导出查询
        /// <summary>
        /// 券明细列表导出查询
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <param name="limit"></param>
        /// <param name="searchAfterID"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetExportList(string selectWhereJson, int limit, long? searchAfterID)
        {
            var filter = GetJsonToSelectWhere(selectWhereJson);

            IList<object> searchAfters = null;
            if (searchAfterID.HasValue)
            {
                searchAfters = new List<object>() { searchAfterID };
            }

            var data = await base.GetListSearchAfterAsync(filterFunc: x => filter, limit: limit, sortExp: p => p.ID, sortType: SortOrder.Descending, searchAfter: searchAfters, trackTotalHits: false);
            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(data.Item2), data.Item1);
        }
        /// <summary>
        /// 获取要导出的总数量
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <returns></returns>
        public async Task<long> GetExportCount(string selectWhereJson)
        {
            var filter = GetJsonToSelectWhere(selectWhereJson);
            var data = await base.GetListAsync(filterFunc: x => filter, limit: 1);
            return data.Item1;
        }

        /// <summary>
        /// 券明细列表导出查询
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="limit"></param>
        /// <param name="searchAfterID"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CardVoucherInfo>, long>> GetExportList(QueryContainer filter, int limit, long? searchAfterID)
        {
            IList<object> searchAfters = null;
            if (searchAfterID.HasValue)
            {
                searchAfters = new List<object>() { searchAfterID };
            }

            var data = await base.GetListSearchAfterAsync(filterFunc: x => filter, limit: limit, sortExp: p => p.ID, sortType: SortOrder.Descending, searchAfter: searchAfters);
            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(data.Item2), data.Item1);
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件拼接成的json字符串
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public string GetSelectWhereJson(VoucherDetailsListViewBase param)
        {
            //取得查询条件
            var filter = GetSelectWhere(param);

            return base.client.RequestResponseSerializer.SerializeToString(filter);
        }

        /// <summary>
        /// 将json字符串转换为查询条件
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <returns></returns>
        private QueryContainer GetJsonToSelectWhere(string selectWhereJson)
        {
            QueryContainer allQuery = new QueryContainerDescriptor<CardVoucherInfo>().Raw(selectWhereJson);

            return allQuery;
        }

        //商场层券查询条件
        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public QueryContainer GetSelectWhere(VoucherDetailsListViewBase param)
        {
            List<QueryContainer> queryList = new List<QueryContainer>();

            //QueryContainer allQuery = null;

            bool needTimeRange = true;


            #region 商场层和集团层和商户层处理
            if (param.MPLevelType == ContractModel.MPLevelType.Mall)    //商场层
            {
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });
                //allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });

                ////1. 商场自己建的券
                //QueryContainer mallOneSelfQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
                ////2. 集团分配到商场的券
                //QueryContainer groupToMallQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group })
                //    && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });

                //QueryContainer mallQuery = mallOneSelfQuery || groupToMallQuery;
                //allQuery = allQuery && mallQuery;
            }
            else if (param.MPLevelType == ContractModel.MPLevelType.Group)   //集团层
            {
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.GroupID), Value = param.GroupID });
                //allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupID), Value = param.GroupID });

                //1. 集团券（集团自建或分配到商场的券）
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
            }
            else   //商户层
            {
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.ShopID), Value = param.ShopID });
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                //allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ShopID), Value = param.ShopID });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
            }

            #endregion

            #region 券模板ID搜索处理
            //商场券模板ID
            if (param.CardVoucherRuleID > 0 || param.CardVoucherRuleID == -1)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.CouponCenterRuleID), Value = param.CardVoucherRuleID });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CouponCenterRuleID), Value = param.CardVoucherRuleID });
            }
            //集团券模板ID
            if (param.GroupRuleID > 0 || param.GroupRuleID == -1)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.GroupRuleID), Value = param.GroupRuleID });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupRuleID), Value = param.GroupRuleID });
            }
            #endregion

            #region 各种时间查询
            //创建时间
            if (param.CreateTimeBegin.HasValue && param.CreateTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = param.CreateTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = param.CreateTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.CreateTimeEnd.HasValue && param.CreateTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), LessThanOrEqualTo = param.CreateTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), LessThanOrEqualTo = param.CreateTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //使用时间(核销时间)
            if (param.OperatorTimeBegin.HasValue && param.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = param.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = param.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OperatorTimeEnd.HasValue && param.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = param.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = param.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //过期时间
            if (param.OverdueTimeBegin.HasValue && param.OverdueTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = param.OverdueTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = param.OverdueTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OverdueTimeEnd.HasValue && param.OverdueTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = param.OverdueTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = param.OverdueTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //领取时间
            if (param.ReceiveTimeBegin.HasValue && param.ReceiveTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), GreaterThanOrEqualTo = param.ReceiveTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), GreaterThanOrEqualTo = param.ReceiveTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.ReceiveTimeEnd.HasValue && param.ReceiveTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), LessThanOrEqualTo = param.ReceiveTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), LessThanOrEqualTo = param.ReceiveTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //启用时间
            if (param.EnableTimeBegin.HasValue && param.EnableTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), GreaterThanOrEqualTo = param.EnableTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), GreaterThanOrEqualTo = param.EnableTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.EnableTimeEnd.HasValue && param.EnableTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), LessThanOrEqualTo = param.EnableTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), LessThanOrEqualTo = param.EnableTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            #endregion

            #region 用户
            if (param.UserID > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.UserID), Value = param.UserID });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UserID), Value = param.UserID });
            }
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Mobile });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Mobile });
            }
            if (!string.IsNullOrEmpty(param.NickName))
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.NickName) + _keyword, Value = param.NickName });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.NickName) + _keyword, Value = param.NickName });
            }
            #endregion

            if (!string.IsNullOrEmpty(param.Name))
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Name });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Name });
            }

            if (param.ReceiveState > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = param.ReceiveState });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = param.ReceiveState });
            }

            if (param.State > 0)
            {
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = param.State });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = param.State });
            }
            else
            {
                var stateDeletedQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = Enum.State.Deleted });

                queryList.Add(new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { stateDeletedQuery } }));
                //allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { stateDeletedQuery } });
            }

            //if (param.UseState > 0)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = param.UseState });
            //}
            GetUseStateFilter(queryList, param.UseState);

            if (!string.IsNullOrEmpty(param.VCode))
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.VCode });
                // allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.VCode });
            }

            if (param.Verification > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = param.Verification });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = param.Verification });
            }

            if (param.VerificationSource > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.VerificationSource), Value = param.VerificationSource });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VerificationSource), Value = param.VerificationSource });
            }

            if (param.Type > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = param.Type });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = param.Type });
            }

            if (param.PutInChannelIDs != null && param.PutInChannelIDs.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = PutInChannel.PICID, Terms = param.PutInChannelIDs.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInChannel.PICID, Terms = param.PutInChannelIDs.ConvertAll(x => (object)x) });
            }

            if (param.ThirdPartyIDs != null && param.ThirdPartyIDs.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.ThirdPartyID) + _keyword, Terms = param.ThirdPartyIDs.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.ThirdPartyID) + _keyword, Terms = param.ThirdPartyIDs.ConvertAll(x => (object)x) });
            }

            //发券名称
            if (!string.IsNullOrEmpty(param.ThirdPartyName))
            {
                needTimeRange = false;
                //全字匹配
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = param.ThirdPartyName });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = param.ThirdPartyName });
                //模糊匹配（like "%快来领券%"）
                //allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = "*" + param.ThirdPartyName + "*" });

            }

            if (param.ThirdPartyItemIDs != null && param.ThirdPartyItemIDs.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = PutInCouponManage.TPIID + _keyword, Terms = param.ThirdPartyItemIDs.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInCouponManage.TPIID + _keyword, Terms = param.ThirdPartyItemIDs.ConvertAll(x => (object)x) });
            }

            if (param.BussinessIDs != null && param.BussinessIDs.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.BussinessID) + _keyword, Terms = param.BussinessIDs.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.BussinessID) + _keyword, Terms = param.BussinessIDs.ConvertAll(x => (object)x) });
            }

            if (param.TraceIDs != null && param.TraceIDs.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.TraceID) + _keyword, Terms = param.TraceIDs.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.TraceID) + _keyword, Terms = param.TraceIDs.ConvertAll(x => (object)x) });
            }

            #region 核销商场/商户名称、核销人名称
            if (!string.IsNullOrEmpty(param.OperatorName))
            {
                needTimeRange = false;
                //全字匹配
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorName) + _keyword, Value = param.OperatorName });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorName) + _keyword, Value = param.OperatorName });
            }

            if (param.OperatorMallOrShopIDList != null && param.OperatorMallOrShopIDList.Count > 0)
            {
                needTimeRange = false;
                QueryContainer msq = null;
                foreach (var operatorMallOrShopID in param.OperatorMallOrShopIDList)
                {
                    var mq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = operatorMallOrShopID });
                    var sq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = operatorMallOrShopID });
                    msq = msq || mq || sq;
                }
                queryList.Add(msq);
                //allQuery = allQuery && msq;
            }
            #endregion

            if (param.PlatformType > 0)
            {
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.PlatformType), Value = param.PlatformType });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PlatformType), Value = param.PlatformType });
            }

            if (param.PutInLevelType > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.PutInLevelType), Value = param.PutInLevelType });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PutInLevelType), Value = param.PutInLevelType });
            }

            #region 券所属方查询
            switch (param.BlevelType)
            {
                case ContractModel.BlevelType.Mall:  //商场券
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });
                    break;
                case ContractModel.BlevelType.Shop: //商户券
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.Shop_And_ShopToMall: //商户券 和 商户赠与商场券
                    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    break;
            }
            #endregion

            if (param.JoinMallIDList != null && param.JoinMallIDList.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.JoinMallIDList), Terms = param.JoinMallIDList.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.JoinMallIDList), Terms = param.JoinMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.SendMallIDList != null && param.SendMallIDList.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.MallID), Terms = param.SendMallIDList.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.MallID), Terms = param.SendMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.OperatorMallIDIDList != null && param.OperatorMallIDIDList.Count > 0)
            {
                needTimeRange = false;
                queryList.Add(new TermsQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Terms = param.OperatorMallIDIDList.ConvertAll(x => (object)x) });
                //allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Terms = param.OperatorMallIDIDList.ConvertAll(x => (object)x) });
            }

            //券转赠
            if (param.IsDonation.HasValue)
            {
                needTimeRange = false;
                queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.IsDonation), Value = param.IsDonation });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.IsDonation), Value = param.IsDonation });
            }

            #region 组合搜索
            if (!string.IsNullOrWhiteSpace(param.Combination))
            {
                needTimeRange = false;

                QueryContainer mvnQuery = null;

                var mobileQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Combination });
                var vcodeQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.Combination });
                var nameQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Combination });

                mvnQuery = mobileQuery || vcodeQuery || nameQuery;
                queryList.Add(mvnQuery);
                //allQuery = allQuery && mvnQuery;
            }
            #endregion

            if (needTimeRange)
            {
                queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = DateTime.Now.AddDays(-10).ToUniversalTime().ToString(_dateTimeFormat) });
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = DateTime.Now.AddDays(-10).ToUniversalTime().ToString(_dateTimeFormat) });
            }

            BoolQuery boolQuery = new BoolQuery();
            boolQuery.Filter = queryList;

            //string whereJson = base.client.RequestResponseSerializer.SerializeToString(boolQuery);

            return boolQuery;
        }
        #endregion

        #region 获取即将过期的券【券过期推送服务使用】

        /// <summary>
        /// 获取即将过期的券【券过期服务使用】
        /// </summary>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="pageSize">数量</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <returns></returns>
        //public async Task<List<CardVoucherInfo>> GetExpiredCouponAll(DateTime overdueTime, List<int> tplst, long mallID, long id = 0)
        //{
        //    List<QueryContainer> queryList = new List<QueryContainer>();

        //    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });
        //    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = State.Normal });
        //    queryList.Add(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = ReceiveState.Receive });
        //    //QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });
        //    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = State.Normal });
        //    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = ReceiveState.Receive });
        //    //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Normal });
        //    GetUseStateFilter(queryList, UseCouponState.Normal);

        //    //过期时间
        //    queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = overdueTime.ToUniversalTime().ToString(_dateTimeFormat) });
        //    queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = overdueTime.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });
        //    //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = overdueTime.ToUniversalTime().ToString(_dateTimeFormat) });
        //    //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = overdueTime.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });

        //    #region 券类别
        //    QueryContainer typeQuery = null;
        //    foreach (var type in tplst)
        //    {
        //        typeQuery = typeQuery || new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = type });
        //    }
        //    if (typeQuery != null)
        //    {
        //        queryList.Add(typeQuery);
        //        //allQuery = allQuery && typeQuery;
        //    }
        //    #endregion

        //    //ID分页
        //    queryList.Add(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = id.ToString() });
        //    //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = id.ToString() });

        //    BoolQuery boolQuery = new BoolQuery();
        //    boolQuery.Filter = queryList;

        //    //includes
        //    SourceFilterDescriptor<CardVoucherInfo> sourceFilter = new SourceFilterDescriptor<CardVoucherInfo>();
        //    sourceFilter.Includes(ic => ic.Fields(fd => fd.ID, fd => fd.UserID, fd => fd.Name, fd => fd.EnableTime, fd => fd.OverdueTime, fd => fd.Type));

        //    var data = await base.GetListAsync(filterFunc: x => boolQuery, includeFieldFunc: sc => sourceFilter, limit: 10000, sortExp: p => p.ID, sortType: SortOrder.Ascending, trackTotalHits: false);
        //    return data.Item2;
        //}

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

        /// <summary>
        /// 猫管家券核销列表导出任务用
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public QueryContainer GetSelectWhereForUseDetail(VoucherDetailsListViewBase param)
        {
            QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = param.MallID })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = param.ShopID })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = param.Verification })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = param.UseState });

            #region 各种时间查询
            //使用时间(核销时间)
            if (param.OperatorTimeBegin.HasValue && param.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = param.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OperatorTimeEnd.HasValue && param.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = param.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            #endregion

            return allQuery;
        }

        #region 猫管家券核销列表导出任务用
        /// <summary>
        /// 猫管家券核销列表导出任务用 - 分页查询数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize)
        {
            QueryContainer allQuery = GetUseDetailListFilter(request);

            int skipCount = (pageIndex - 1) * pageSize;
            var resultTup = await base.GetListAsync(filterFunc: x => allQuery, limit: pageSize, skip: skipCount, sortExp: x => x.OperatorTime, sortType: SortOrder.Descending, trackTotalHits: false);
            return resultTup.Item2;
        }

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 总数据量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetUseDetailListTotalCount(UseDetailExportParam request)
        {
            QueryContainer allQuery = GetUseDetailListFilter(request);
            var resultTup = await base.GetListAsync(filterFunc: x => allQuery, limit: 1);
            return resultTup.Item1;
        }

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private QueryContainer GetUseDetailListFilter(UseDetailExportParam request)
        {
            QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = request.MallID })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = request.ShopID })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = request.Verification })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Used });

            #region 各种时间查询
            //使用时间(核销时间)
            if (request.OperatorTimeBegin.HasValue && request.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = request.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (request.OperatorTimeEnd.HasValue && request.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = request.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            #endregion

            return allQuery;
        }
        #endregion



        #region 控制台导出数据查询专用
        //控制台导出数据查询专用
        /// <summary>
        /// 控制台导出数据查询专用
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        //public async Task<Tuple<long, List<CardVoucherInfo>>> GetListForConsoleExport(long mallID, DateTime operatorTimeBegin, DateTime operatorTimeEnd, long maxID, int pageSize)
        //{
        //    QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });

        //    if (maxID > 0)
        //    {
        //        allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = maxID.ToString() });
        //    }

        //    #region 各种时间查询
        //    //使用时间(核销时间)
        //    allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = operatorTimeBegin.ToUniversalTime().ToString(_dateTimeFormat) });
        //    allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = operatorTimeEnd.ToUniversalTime().ToString(_dateTimeFormat) });
        //    #endregion

        //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Used });
        //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = CardVoucherType.ParkingTicket });

        //    //取得查询条件
        //    var filter = allQuery;


        //    return await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Ascending);
        //}
        #endregion
    }
}
