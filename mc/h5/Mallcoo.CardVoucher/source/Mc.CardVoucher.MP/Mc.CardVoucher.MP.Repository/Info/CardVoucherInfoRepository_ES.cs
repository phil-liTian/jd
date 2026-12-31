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

            var data = await base.GetListAsync(filterFunc: x => pageTup.Item1, limit: param.PageSize, sortExp: p => p.ID, sortType: pageTup.Item2);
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

            var data = await base.GetListSearchAfterAsync(filterFunc: x => filter, limit: limit, sortExp: p => p.ID, sortType: SortOrder.Descending, searchAfter: searchAfters);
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
            QueryContainer allQuery = null;


            #region 商场层和集团层和商户层处理
            if (param.MPLevelType == ContractModel.MPLevelType.Mall)    //商场层
            {
                allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });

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
                allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupID), Value = param.GroupID });

                //1. 集团券（集团自建或分配到商场的券）
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
            }
            else   //商户层
            {
                allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ShopID), Value = param.ShopID });
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
            }

            #endregion

            #region 券模板ID搜索处理
            //商场券模板ID
            if (param.CardVoucherRuleID > 0 || param.CardVoucherRuleID == -1)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CouponCenterRuleID), Value = param.CardVoucherRuleID });
            }
            //集团券模板ID
            if (param.GroupRuleID > 0 || param.GroupRuleID == -1)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupRuleID), Value = param.GroupRuleID });
            }
            #endregion

            #region 各种时间查询
            //创建时间
            if (param.CreateTimeBegin.HasValue && param.CreateTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = param.CreateTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.CreateTimeEnd.HasValue && param.CreateTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), LessThanOrEqualTo = param.CreateTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //使用时间(核销时间)
            if (param.OperatorTimeBegin.HasValue && param.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = param.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OperatorTimeEnd.HasValue && param.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = param.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //过期时间
            if (param.OverdueTimeBegin.HasValue && param.OverdueTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = param.OverdueTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OverdueTimeEnd.HasValue && param.OverdueTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = param.OverdueTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //领取时间
            if (param.ReceiveTimeBegin.HasValue && param.ReceiveTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), GreaterThanOrEqualTo = param.ReceiveTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.ReceiveTimeEnd.HasValue && param.ReceiveTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), LessThanOrEqualTo = param.ReceiveTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //启用时间
            if (param.EnableTimeBegin.HasValue && param.EnableTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), GreaterThanOrEqualTo = param.EnableTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.EnableTimeEnd.HasValue && param.EnableTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), LessThanOrEqualTo = param.EnableTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            #endregion

            #region 用户
            if (param.UserID > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UserID), Value = param.UserID });
            }
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Mobile });
            }
            if (!string.IsNullOrEmpty(param.NickName))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.NickName) + _keyword, Value = param.NickName });
            }
            #endregion

            if (!string.IsNullOrEmpty(param.Name))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Name });
            }

            if (param.ReceiveState > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = param.ReceiveState });
            }

            if (param.State > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = param.State });
            }
            else
            {
                var stateDeletedQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = Enum.State.Deleted });
                allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { stateDeletedQuery } });
            }

            //if (param.UseState > 0)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = param.UseState });
            //}
            allQuery = GetUseStateFilter(allQuery, param.UseState);

            if (!string.IsNullOrEmpty(param.VCode))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.VCode });
            }

            if (param.Verification > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = param.Verification });
            }

            if (param.VerificationSource > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VerificationSource), Value = param.VerificationSource });
            }

            if (param.Type > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = param.Type });
            }

            if (param.PutInChannelIDs != null && param.PutInChannelIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInChannel.PICID, Terms = param.PutInChannelIDs.ConvertAll(x => (object)x) });
            }

            if (param.ThirdPartyIDs != null && param.ThirdPartyIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.ThirdPartyID) + _keyword, Terms = param.ThirdPartyIDs.ConvertAll(x => (object)x) });
            }

            //发券名称
            if (!string.IsNullOrEmpty(param.ThirdPartyName))
            {
                //全字匹配
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = param.ThirdPartyName });
                //模糊匹配（like "%快来领券%"）
                //allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = "*" + param.ThirdPartyName + "*" });

            }

            if (param.ThirdPartyItemIDs != null && param.ThirdPartyItemIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInCouponManage.TPIID + _keyword, Terms = param.ThirdPartyItemIDs.ConvertAll(x => (object)x) });
            }

            if (param.BussinessIDs != null && param.BussinessIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.BussinessID) + _keyword, Terms = param.BussinessIDs.ConvertAll(x => (object)x) });
            }

            if (param.TraceIDs != null && param.TraceIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.TraceID) + _keyword, Terms = param.TraceIDs.ConvertAll(x => (object)x) });
            }

            #region 核销商场/商户名称、核销人名称
            if (!string.IsNullOrEmpty(param.OperatorName))
            {
                //全字匹配
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorName) + _keyword, Value = param.OperatorName });
            }

            if (param.OperatorMallOrShopIDList != null && param.OperatorMallOrShopIDList.Count > 0)
            {
                QueryContainer msq = null;
                foreach (var operatorMallOrShopID in param.OperatorMallOrShopIDList)
                {
                    var mq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = operatorMallOrShopID });
                    var sq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = operatorMallOrShopID });
                    msq = msq || mq || sq;
                }
                allQuery = allQuery && msq;
            }
            #endregion

            if (param.PlatformType > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PlatformType), Value = param.PlatformType });
            }

            if (param.PutInLevelType > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PutInLevelType), Value = param.PutInLevelType });
            }

            #region 券所属方查询
            switch (param.BlevelType)
            {
                case ContractModel.BlevelType.Mall:  //商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });
                    break;
                case ContractModel.BlevelType.Shop: //商户券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.Shop_And_ShopToMall: //商户券 和 商户赠与商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    break;
            }
            #endregion

            if (param.JoinMallIDList != null && param.JoinMallIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.JoinMallIDList), Terms = param.JoinMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.SendMallIDList != null && param.SendMallIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.MallID), Terms = param.SendMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.OperatorMallIDIDList != null && param.OperatorMallIDIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Terms = param.OperatorMallIDIDList.ConvertAll(x => (object)x) });
            }

            //券转赠
            if (param.IsDonation.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.IsDonation), Value = param.IsDonation });
            }

            #region 组合搜索
            if (!string.IsNullOrWhiteSpace(param.Combination))
            {
                QueryContainer mvnQuery = null;

                var mobileQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Combination });
                var vcodeQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.Combination });
                var nameQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Combination });

                mvnQuery = mobileQuery || vcodeQuery || nameQuery;
                allQuery = allQuery && mvnQuery;
            }
            #endregion

            return allQuery;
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
        public async Task<List<CardVoucherInfo>> GetExpiredCouponAll(DateTime overdueTime, List<int> tplst, long mallID, long id = 0)
        {
            QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = mallID });
            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = State.Normal });
            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = ReceiveState.Receive });
            //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = UseCouponState.Normal });
            allQuery = GetUseStateFilter(allQuery, UseCouponState.Normal);

            //过期时间
            allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = overdueTime.ToUniversalTime().ToString(_dateTimeFormat) });
            allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = overdueTime.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });

            #region 券类别
            QueryContainer typeQuery = null;
            foreach (var type in tplst)
            {
                typeQuery = typeQuery || new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = type });
            }
            if (typeQuery != null)
            {
                allQuery = allQuery && typeQuery;
            }
            #endregion

            //ID分页
            allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ID), GreaterThan = id.ToString() });

            //includes
            SourceFilterDescriptor<CardVoucherInfo> sourceFilter = new SourceFilterDescriptor<CardVoucherInfo>();
            sourceFilter.Includes(ic => ic.Fields(fd => fd.ID, fd => fd.UserID, fd => fd.Name, fd => fd.EnableTime, fd => fd.OverdueTime, fd => fd.Type));

            var data = await base.GetListAsync(filterFunc: x => allQuery, includeFieldFunc: sc => sourceFilter, limit: 10000, sortExp: p => p.ID, sortType: SortOrder.Ascending);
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
        private QueryContainer GetUseStateFilter(QueryContainer allQuery, UseCouponState useState)
        {
            return CardVoucherInfoEsUtil.GetUseStateFilter(allQuery, useState, _dateTimeFormat);
        }
        #endregion

        public QueryContainer GetSelectWhereForUseDetail(VoucherDetailsListViewBase param)
        {
            QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = param.MallID })
                 && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = param.ShopID });


            //#region 商场层和集团层和商户层处理
            //if (param.MPLevelType == ContractModel.MPLevelType.Mall)    //商场层
            //{
            //    allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });

            //    ////1. 商场自己建的券
            //    //QueryContainer mallOneSelfQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
            //    ////2. 集团分配到商场的券
            //    //QueryContainer groupToMallQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group })
            //    //    && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });

            //    //QueryContainer mallQuery = mallOneSelfQuery || groupToMallQuery;
            //    //allQuery = allQuery && mallQuery;
            //}
            //else if (param.MPLevelType == ContractModel.MPLevelType.Group)   //集团层
            //{
            //    allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupID), Value = param.GroupID });

            //    //1. 集团券（集团自建或分配到商场的券）
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
            //}
            //else   //商户层
            //{
            //    allQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.MallID), Value = param.MallID });
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ShopID), Value = param.ShopID });
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
            //}

            //#endregion

            //#region 券模板ID搜索处理
            ////商场券模板ID
            //if (param.CardVoucherRuleID > 0 || param.CardVoucherRuleID == -1)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CouponCenterRuleID), Value = param.CardVoucherRuleID });
            //}
            ////集团券模板ID
            //if (param.GroupRuleID > 0 || param.GroupRuleID == -1)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.GroupRuleID), Value = param.GroupRuleID });
            //}
            //#endregion

            #region 各种时间查询
            //创建时间
            if (param.CreateTimeBegin.HasValue && param.CreateTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), GreaterThanOrEqualTo = param.CreateTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.CreateTimeEnd.HasValue && param.CreateTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.CreateTime), LessThanOrEqualTo = param.CreateTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //使用时间(核销时间)
            if (param.OperatorTimeBegin.HasValue && param.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), GreaterThanOrEqualTo = param.OperatorTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OperatorTimeEnd.HasValue && param.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OperatorTime), LessThanOrEqualTo = param.OperatorTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //过期时间
            if (param.OverdueTimeBegin.HasValue && param.OverdueTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), GreaterThanOrEqualTo = param.OverdueTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.OverdueTimeEnd.HasValue && param.OverdueTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.OverdueTime), LessThanOrEqualTo = param.OverdueTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //领取时间
            if (param.ReceiveTimeBegin.HasValue && param.ReceiveTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), GreaterThanOrEqualTo = param.ReceiveTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.ReceiveTimeEnd.HasValue && param.ReceiveTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.ReceiveTime), LessThanOrEqualTo = param.ReceiveTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            //启用时间
            if (param.EnableTimeBegin.HasValue && param.EnableTimeBegin.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), GreaterThanOrEqualTo = param.EnableTimeBegin.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (param.EnableTimeEnd.HasValue && param.EnableTimeEnd.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(CardVoucherInfo.EnableTime), LessThanOrEqualTo = param.EnableTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            #endregion

            #region 用户
            if (param.UserID > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UserID), Value = param.UserID });
            }
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Mobile });
            }
            if (!string.IsNullOrEmpty(param.NickName))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.NickName) + _keyword, Value = param.NickName });
            }
            #endregion

            if (!string.IsNullOrEmpty(param.Name))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Name });
            }

            if (param.ReceiveState > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ReceiveState), Value = param.ReceiveState });
            }

            if (param.State > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = param.State });
            }
            else
            {
                var stateDeletedQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.State), Value = Enum.State.Deleted });
                allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { stateDeletedQuery } });
            }

            //if (param.UseState > 0)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.UseState), Value = param.UseState });
            //}
            allQuery = GetUseStateFilter(allQuery, param.UseState);

            if (!string.IsNullOrEmpty(param.VCode))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.VCode });
            }

            if (param.Verification > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Verification), Value = param.Verification });
            }

            if (param.VerificationSource > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VerificationSource), Value = param.VerificationSource });
            }

            if (param.Type > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Type), Value = param.Type });
            }

            if (param.PutInChannelIDs != null && param.PutInChannelIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInChannel.PICID, Terms = param.PutInChannelIDs.ConvertAll(x => (object)x) });
            }

            if (param.ThirdPartyIDs != null && param.ThirdPartyIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.ThirdPartyID) + _keyword, Terms = param.ThirdPartyIDs.ConvertAll(x => (object)x) });
            }

            //发券名称
            if (!string.IsNullOrEmpty(param.ThirdPartyName))
            {
                //全字匹配
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = param.ThirdPartyName });
                //模糊匹配（like "%快来领券%"）
                //allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(CardVoucherInfo.ThirdPartyName) + _keyword, Value = "*" + param.ThirdPartyName + "*" });

            }

            if (param.ThirdPartyItemIDs != null && param.ThirdPartyItemIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = PutInCouponManage.TPIID + _keyword, Terms = param.ThirdPartyItemIDs.ConvertAll(x => (object)x) });
            }

            if (param.BussinessIDs != null && param.BussinessIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.BussinessID) + _keyword, Terms = param.BussinessIDs.ConvertAll(x => (object)x) });
            }

            if (param.TraceIDs != null && param.TraceIDs.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.TraceID) + _keyword, Terms = param.TraceIDs.ConvertAll(x => (object)x) });
            }

            #region 核销商场/商户名称、核销人名称
            if (!string.IsNullOrEmpty(param.OperatorName))
            {
                //全字匹配
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorName) + _keyword, Value = param.OperatorName });
            }

            if (param.OperatorMallOrShopIDList != null && param.OperatorMallOrShopIDList.Count > 0)
            {
                QueryContainer msq = null;
                foreach (var operatorMallOrShopID in param.OperatorMallOrShopIDList)
                {
                    var mq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Value = operatorMallOrShopID });
                    var sq = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.OperatorShopID), Value = operatorMallOrShopID });
                    msq = msq || mq || sq;
                }
                allQuery = allQuery && msq;
            }
            #endregion

            if (param.PlatformType > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PlatformType), Value = param.PlatformType });
            }

            if (param.PutInLevelType > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.PutInLevelType), Value = param.PutInLevelType });
            }

            #region 券所属方查询
            switch (param.BlevelType)
            {
                case ContractModel.BlevelType.Mall:  //商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Mall });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Group });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.Distribution });
                    break;
                case ContractModel.BlevelType.Shop: //商户券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.CreateLevelType), Value = CreateLevelType.OneSelf });
                    break;
                case ContractModel.BlevelType.Shop_And_ShopToMall: //商户券 和 商户赠与商场券
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.LevelType), Value = LevelType.Shop });
                    break;
            }
            #endregion

            if (param.JoinMallIDList != null && param.JoinMallIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.JoinMallIDList), Terms = param.JoinMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.SendMallIDList != null && param.SendMallIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.MallID), Terms = param.SendMallIDList.ConvertAll(x => (object)x) });
            }

            if (param.OperatorMallIDIDList != null && param.OperatorMallIDIDList.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(CardVoucherInfo.OperatorMallID), Terms = param.OperatorMallIDIDList.ConvertAll(x => (object)x) });
            }

            //券转赠
            if (param.IsDonation.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.IsDonation), Value = param.IsDonation });
            }

            #region 组合搜索
            if (!string.IsNullOrWhiteSpace(param.Combination))
            {
                QueryContainer mvnQuery = null;

                var mobileQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Mobile) + _keyword, Value = param.Combination });
                var vcodeQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.VCode) + _keyword, Value = param.Combination });
                var nameQuery = new QueryContainer(new TermQuery() { Field = nameof(CardVoucherInfo.Name) + _keyword, Value = param.Combination });

                mvnQuery = mobileQuery || vcodeQuery || nameQuery;
                allQuery = allQuery && mvnQuery;
            }
            #endregion

            return allQuery;
        }
    }
}
