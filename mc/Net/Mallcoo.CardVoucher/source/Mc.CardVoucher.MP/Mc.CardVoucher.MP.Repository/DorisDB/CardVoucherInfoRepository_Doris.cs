using Dapper;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Ado;
using Mc.CardVoucher.Repository.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.DorisDB
{
    /// <summary>
    /// 券明细表查询 - doris仓储
    /// </summary>
    public class CardVoucherInfoRepository_Doris
    {
        Type type;
        public CardVoucherInfoRepository_Doris()
        {
            type = typeof(CardVoucherInfo);
        }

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
            QueryModel queryModel = GetSelectWhere(param);

            //获取总数量
            string sqlCount = $"SELECT COUNT(*) FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;
            long count = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                count = con.QuerySingle<long>(sqlCount, queryModel.Paras);
            }

            //获取列表
            //跳过的数量
            int skip = (param.PageIndex - 1) * param.PageSize;
            queryModel.Sql += $" order by ID desc limit {skip},{param.PageSize} ";
            queryModel.Sql = $"SELECT * FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;

            IEnumerable<CardVoucherInfo> couponList = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                couponList = await con.QueryAsync<CardVoucherInfo>(queryModel.Sql, queryModel.Paras);
            }

            if (couponList == null)
            {
                return new Tuple<List<CardVoucherInfo>, long>(new List<CardVoucherInfo>(), count);
            }
            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(couponList.ToList()), count);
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
            QueryModel queryModel = GetSelectWhere(param);

            //获取当前条件下的总数量
            long sumCount = await GetPageWithOutPageNumberSumCount(queryModel);
            if (sumCount <= 0)
            {
                return new Tuple<List<CardVoucherInfo>, long>(new List<CardVoucherInfo>(), 0);
            }

            //分页
            GetPageWhere(param, queryModel);

            queryModel.Sql += $" limit {param.PageSize} ";
            queryModel.Sql = $"SELECT * FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;
            Console.WriteLine("GetPageWithOutPageNumber sql语句：" + queryModel.Sql.ToString());

            IEnumerable<CardVoucherInfo> couponList = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                couponList = await con.QueryAsync<CardVoucherInfo>(queryModel.Sql, queryModel.Paras);
            }

            if (couponList == null)
            {
                return new Tuple<List<CardVoucherInfo>, long>(new List<CardVoucherInfo>(), sumCount);
            }

            if (param.PageType == PageType.PrevPage || param.PageType == PageType.EndPage)
            {
                couponList = couponList.Reverse();
            }

            return new Tuple<List<CardVoucherInfo>, long>(HandleCouponHelper.HandleCouponList(couponList.ToList()), sumCount);
        }

        /// <summary>
        /// 获取无页码分页的总数据量
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<long> GetPageWithOutPageNumberSumCount(QueryModel queryModel)
        {
            string countSql = $"SELECT COUNT(*) FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;
            long count = 0;
            Console.WriteLine("GetPageWithOutPageNumberSumCount的sql语句是：" + countSql);
            using (var con = ConnectionFactory.CreateConnection())
            {
                Console.WriteLine("GetPageWithOutPageNumberSumCount 打开连接，开始查数据库");
                count = await con.QuerySingleAsync<long>(countSql, queryModel.Paras);
                Console.WriteLine("GetPageWithOutPageNumberSumCount查询结束，获取到的count值是：" + count);
            }
            Console.WriteLine("GetPageWithOutPageNumberSumCount返回count");
            return count;
        }

        /// <summary>
        /// 获取分页处理
        /// </summary>
        /// <param name="param"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        private void GetPageWhere(VoucherDetailsListViewNoNumber param, QueryModel queryModel)
        {
            switch (param.PageType)
            {
                //首页
                case ContractModel.PageType.HomePage:
                    queryModel.Sql += " order by ID desc ";
                    break;
                //上一页
                case ContractModel.PageType.PrevPage:
                    queryModel.Sql += $" and {nameof(CardVoucherInfo.ID)} > {param.PageID} order by ID asc";
                    break;
                case ContractModel.PageType.NextPage:
                    queryModel.Sql += $" and {nameof(CardVoucherInfo.ID)} < {param.PageID} order by ID desc";
                    break;
                case ContractModel.PageType.EndPage:
                    queryModel.Sql += " order by ID asc ";
                    break;
            }
        }
        #endregion

        #region 券明细列表导出查询
        /// <summary>
        /// 券明细列表导出查询
        /// </summary>
        /// <param name="param"></param>
        /// <param name="limit"></param>
        /// <param name="searchAfterID"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetExportList(VoucherDetailsListViewNoNumber param, int limit, long? searchAfterID)
        {
            QueryModel queryModel = GetSelectWhere(param);

            if (searchAfterID.HasValue)
            {
                queryModel.Sql += $" and {nameof(CardVoucherInfo.ID)} < {searchAfterID}";
            }

            queryModel.Sql += $" order by ID desc limit {limit} ";
            queryModel.Sql = $"SELECT * FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;

            IEnumerable<CardVoucherInfo> couponList = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                couponList = await con.QueryAsync<CardVoucherInfo>(queryModel.Sql, queryModel.Paras);
            }

            if (couponList == null)
            {
                return new List<CardVoucherInfo>();
            }
            return HandleCouponHelper.HandleCouponList(couponList.ToList());
        }
        /// <summary>
        /// 获取要导出的总数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetExportCount(VoucherDetailsListViewNoNumber param)
        {
            //取得查询条件
            QueryModel queryModel = GetSelectWhere(param);
            queryModel.Sql = $"SELECT COUNT(*) FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;
            long count = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                count = con.QuerySingle<long>(queryModel.Sql, queryModel.Paras);
            }
            return count;
        }

        /// <summary>
        /// 券明细列表导出查询
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        //public async Task<List<CardVoucherInfo>> GetExportList(QueryModel queryModel, int limit, long? searchAfterID)
        //{
        //    if (searchAfterID.HasValue)
        //    {
        //        queryModel.Sql += $"and {nameof(CardVoucherInfo.ID)} < {searchAfterID}";
        //    }

        //    queryModel.Sql += $" order by ID desc limit {limit} ";
        //    queryModel.Sql = $"SELECT * FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;

        //    IEnumerable<CardVoucherInfo> couponList = null;
        //    using (var con = ConnectionFactory.CreateConnection())
        //    {
        //        couponList = await con.QueryAsync<CardVoucherInfo>(queryModel.Sql, queryModel.Paras);
        //    }

        //    if (couponList == null)
        //    {
        //        return new List<CardVoucherInfo>();
        //    }
        //    return HandleCouponHelper.HandleCouponList(couponList.ToList());
        //}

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
            var queryModel = GetSelectWhere(param);

            return Newtonsoft.Json.JsonConvert.SerializeObject(queryModel);
        }

        /// <summary>
        /// 将json字符串转换为查询条件
        /// </summary>
        /// <param name="selectWhereJson"></param>
        /// <returns></returns>
        private QueryModel GetJsonToSelectWhere(string selectWhereJson)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<QueryModel>(selectWhereJson);
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="param">券明细查询条件DTO</param>
        /// <returns></returns>
        public QueryModel GetSelectWhere(VoucherDetailsListViewBase param)
        {
            StringBuilder sql = new StringBuilder();
            DynamicParameters paras = new DynamicParameters();

            bool needTimeRange = true;

            #region 商场层和集团层和商户层处理
            if (param.MPLevelType == ContractModel.MPLevelType.Mall)    //商场层
            {
                sql.Append($" {nameof(CardVoucherInfo.MallID)} = @MallID");
                paras.Add("@MallID", param.MallID);
            }
            else if (param.MPLevelType == ContractModel.MPLevelType.Group)   //集团层
            {
                sql.Append($" {nameof(CardVoucherInfo.GroupID)} = @GroupID");
                paras.Add("@GroupID", param.GroupID);

                sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                paras.Add("@LevelType", LevelType.Group);
            }
            else   //商户层
            {
                sql.Append($" {nameof(CardVoucherInfo.MallID)} = @MallID");
                paras.Add("@MallID", param.MallID);
                sql.Append($" and {nameof(CardVoucherInfo.ShopID)} = @ShopID");
                paras.Add("@ShopID", param.ShopID);
                sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                paras.Add("@LevelType", LevelType.Shop);
            }
            sql.Insert(0, " where ");

            #endregion

            #region 券模板ID搜索处理
            //商场券模板ID
            if (param.CardVoucherRuleID > 0 || param.CardVoucherRuleID == -1)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.CouponCenterRuleID)} = @CouponCenterRuleID");
                paras.Add("@CouponCenterRuleID", param.CardVoucherRuleID);
            }
            //集团券模板ID
            if (param.GroupRuleID > 0 || param.GroupRuleID == -1)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.GroupRuleID)} = @GroupRuleID");
                paras.Add("@GroupRuleID", param.GroupRuleID);
            }
            #endregion

            #region 各种时间查询
            //创建时间
            if (param.CreateTimeBegin.HasValue && param.CreateTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.CreateTime)} >= @CreateTimeStart");
                paras.Add("@CreateTimeStart", param.CreateTimeBegin);
            }
            if (param.CreateTimeEnd.HasValue && param.CreateTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.CreateTime)} <= @CreateTimeEnd");
                paras.Add("@CreateTimeEnd", param.CreateTimeEnd);
            }
            //使用时间(核销时间)
            if (param.OperatorTimeBegin.HasValue && param.OperatorTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.OperatorTime)} >= @OperatorTimeStart");
                paras.Add("@OperatorTimeStart", param.OperatorTimeBegin);
            }
            if (param.OperatorTimeEnd.HasValue && param.OperatorTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.OperatorTime)} <= @OperatorTimeEnd");
                paras.Add("@OperatorTimeEnd", param.OperatorTimeEnd);
            }
            //过期时间
            if (param.OverdueTimeBegin.HasValue && param.OverdueTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.OverdueTime)} >= @OverdueTimeStart");
                paras.Add("@OverdueTimeStart", param.OverdueTimeBegin);
            }
            if (param.OverdueTimeEnd.HasValue && param.OverdueTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.OverdueTime)} <= @OverdueTimeEnd");
                paras.Add("@OverdueTimeEnd", param.OverdueTimeEnd);
            }
            //领取时间
            if (param.ReceiveTimeBegin.HasValue && param.ReceiveTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.ReceiveTime)} >= @ReceiveTimeStart");
                paras.Add("@ReceiveTimeStart", param.ReceiveTimeBegin);
            }
            if (param.ReceiveTimeEnd.HasValue && param.ReceiveTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.ReceiveTime)} <= @ReceiveTimeEnd");
                paras.Add("@ReceiveTimeEnd", param.ReceiveTimeEnd);
            }
            //启用时间
            if (param.EnableTimeBegin.HasValue && param.EnableTimeBegin.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.EnableTime)} >= @EnableTimeStart");
                paras.Add("@EnableTimeStart", param.EnableTimeBegin);
            }
            if (param.EnableTimeEnd.HasValue && param.EnableTimeEnd.Value > DateTime.MinValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.EnableTime)} <= @EnableTimeEnd");
                paras.Add("@EnableTimeEnd", param.EnableTimeEnd);
            }
            #endregion

            #region 用户
            if (param.UserID > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.UserID)} = @UserID");
                paras.Add("@UserID", param.UserID);
            }
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.Mobile)} = @Mobile");
                paras.Add("@Mobile", param.Mobile);
            }
            if (!string.IsNullOrEmpty(param.NickName))
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.NickName)} = @NickName");
                paras.Add("@NickName", param.NickName);
            }
            #endregion

            if (!string.IsNullOrEmpty(param.Name))
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.Name)} = @Name");
                paras.Add("@Name", param.Name);
            }

            if (param.ReceiveState > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.ReceiveState)} = @ReceiveState");
                paras.Add("@ReceiveState", param.ReceiveState);
            }

            if (param.State > 0)
            {
                sql.Append($" and {nameof(CardVoucherInfo.State)} = @State");
                paras.Add("@State", param.State);
            }
            else
            {
                sql.Append($" and {nameof(CardVoucherInfo.State)} != @State");
                paras.Add("@State", Enum.State.Deleted);
            }

            GetUseStateFilter(sql, param.UseState);

            if (!string.IsNullOrEmpty(param.VCode))
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.VCode)} = @VCode");
                paras.Add("@VCode", param.VCode);
            }

            if (param.Verification > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.Verification)} = @Verification");
                paras.Add("@Verification", param.Verification);
            }

            if (param.VerificationSource > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.VerificationSource)} = @VerificationSource");
                paras.Add("@VerificationSource", param.VerificationSource);
            }

            if (param.Type > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.Type)} = @Type");
                paras.Add("@Type", param.Type);
            }

            if (param.PutInChannelIDs != null && param.PutInChannelIDs.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {PutInChannel.PICID} in ({string.Join(",", param.PutInChannelIDs.Select(x => $"'{x}'"))}) ");
            }

            if (param.ThirdPartyIDs != null && param.ThirdPartyIDs.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.ThirdPartyID)} in ({string.Join(",", param.ThirdPartyIDs.Select(x => $"'{x}'"))}) ");
            }

            //发券名称
            if (!string.IsNullOrEmpty(param.ThirdPartyName))
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.ThirdPartyName)} = @ThirdPartyName");
                paras.Add("@ThirdPartyName", param.ThirdPartyName);
            }

            if (param.ThirdPartyItemIDs != null && param.ThirdPartyItemIDs.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {PutInCouponManage.TPIID} in ({string.Join(",", param.ThirdPartyItemIDs.Select(x => $"'{x}'"))}) ");
            }

            if (param.BussinessIDs != null && param.BussinessIDs.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.BussinessID)} in ({string.Join(",", param.BussinessIDs.Select(x => $"'{x}'"))}) ");
            }

            if (param.TraceIDs != null && param.TraceIDs.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.TraceID)} in ({string.Join(",", param.TraceIDs.Select(x => $"'{x}'"))}) ");
            }

            #region 核销商场/商户名称、核销人名称
            if (!string.IsNullOrEmpty(param.OperatorName))
            {
                needTimeRange = false;
                //全字匹配
                sql.Append($" and {nameof(CardVoucherInfo.OperatorName)} = @OperatorName");
                paras.Add("@OperatorName", param.OperatorName);
            }

            if (param.OperatorMallOrShopIDList != null && param.OperatorMallOrShopIDList.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and ({nameof(CardVoucherInfo.OperatorMallID)} in ({string.Join(",", param.OperatorMallOrShopIDList)}) or {nameof(CardVoucherInfo.OperatorShopID)} in ({string.Join(",", param.OperatorMallOrShopIDList)})) ");
            }
            #endregion

            if (param.PlatformType > 0)
            {
                sql.Append($" and {nameof(CardVoucherInfo.PlatformType)} = @PlatformType");
                paras.Add("@PlatformType", param.PlatformType);
            }

            if (param.PutInLevelType > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.PutInLevelType)} = @PutInLevelType");
                paras.Add("@PutInLevelType", param.PutInLevelType);
            }

            #region 券所属方查询
            switch (param.BlevelType)
            {
                case ContractModel.BlevelType.Mall:  //商场券
                    sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                    paras.Add("@LevelType", LevelType.Mall);
                    sql.Append($" and {nameof(CardVoucherInfo.CreateLevelType)} = @CreateLevelType");
                    paras.Add("@CreateLevelType", CreateLevelType.OneSelf);
                    break;
                case ContractModel.BlevelType.GroupToMall:  //集团分配至商场券
                    sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                    paras.Add("@LevelType", LevelType.Group);
                    sql.Append($" and {nameof(CardVoucherInfo.CreateLevelType)} = @CreateLevelType");
                    paras.Add("@CreateLevelType", CreateLevelType.Distribution);
                    break;
                case ContractModel.BlevelType.Shop: //商户券
                    sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                    paras.Add("@LevelType", LevelType.Shop);
                    sql.Append($" and {nameof(CardVoucherInfo.CreateLevelType)} = @CreateLevelType");
                    paras.Add("@CreateLevelType", CreateLevelType.OneSelf);
                    break;
                case ContractModel.BlevelType.Shop_And_ShopToMall: //商户券 和 商户赠与商场券
                    sql.Append($" and {nameof(CardVoucherInfo.LevelType)} = @LevelType");
                    paras.Add("@LevelType", LevelType.Shop);
                    break;
            }
            #endregion

            if (param.JoinMallIDList != null && param.JoinMallIDList.Count > 0)
            {
                needTimeRange = false;
                var joinMallIDListSql = string.Join(" or ", param.JoinMallIDList.Select(id => $"ARRAY_CONTAINS({nameof(CardVoucherInfo.JoinMallIDList)}, {id})"));
                sql.Append($" and ( {joinMallIDListSql} )");
            }

            if (param.SendMallIDList != null && param.SendMallIDList.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.MallID)} in ({string.Join(",", param.SendMallIDList)}) ");
            }

            if (param.OperatorMallIDIDList != null && param.OperatorMallIDIDList.Count > 0)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.OperatorMallID)} in ({string.Join(",", param.OperatorMallIDIDList)}) ");
            }

            //券转赠
            if (param.IsDonation.HasValue)
            {
                needTimeRange = false;
                sql.Append($" and {nameof(CardVoucherInfo.IsDonation)} = @IsDonation");
                paras.Add("@IsDonation", param.IsDonation);
            }

            #region 组合搜索
            if (!string.IsNullOrWhiteSpace(param.Combination))
            {
                needTimeRange = false;

                sql.Append($" and ({nameof(CardVoucherInfo.Mobile)} = @Combination || {nameof(CardVoucherInfo.VCode)} = @Combination || {nameof(CardVoucherInfo.Name)} = @Combination )");
                paras.Add("@Combination", param.Combination);
            }
            #endregion

            if (needTimeRange)
            {
                sql.Append($" and {nameof(CardVoucherInfo.CreateTime)} >= @BaseCreateTime");
                paras.Add("@BaseCreateTime", DateTime.Now.AddDays(-10));
            }

            return new QueryModel(sql.ToString(), paras);
        }

        #region 券表通用的使用状态查询条件拼接
        /// <summary>
        /// 券表通用的使用状态查询条件拼接
        /// </summary>
        /// <param name="sql">全部查询条件</param>
        /// <param name="useState">券使用状态</param>
        /// <returns></returns>
        private void GetUseStateFilter(StringBuilder sql, UseCouponState useState)
        {
            CardVoucherInfoDorisUtil.GetUseStateFilter(sql, useState);
        }
        #endregion

        #endregion

        #region 猫管家券核销列表导出任务用
        /// <summary>
        /// 猫管家券核销列表导出任务用 - 列表分页
        /// </summary>
        /// <param name="request">查询条件对象</param>
        /// <param name="pageSize">每页条数</param>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize)
        {
            QueryModel queryModel = GetUseDetailListFilter(request);

            int skipCount = (pageIndex - 1) * pageSize;

            queryModel.Sql += $" order by {nameof(CardVoucherInfo.OperatorTime)} desc limit {skipCount},{pageSize} ";
            queryModel.Sql = $"SELECT id,PlatformType,Type,Name,VCode,ThirdPartyName,CreateTime,UseState,OperatorTime,Verification,OperatorName,OperatorShopName,OperatorMallName FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;

            IEnumerable<CardVoucherInfo> couponList = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                couponList = await con.QueryAsync<CardVoucherInfo>(queryModel.Sql, queryModel.Paras);
            }
            if (couponList == null)
            {
                couponList = new List<CardVoucherInfo>();
            }
            return couponList.ToList();
        }

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 总数据量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetUseDetailListTotalCount(UseDetailExportParam request)
        {
            QueryModel queryModel = GetUseDetailListFilter(request);
            string sqlCount = $"SELECT COUNT(*) FROM {AdoTypeHelper.GetTableName(type)} " + queryModel.Sql;
            long count = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                count = await con.QuerySingleAsync<long>(sqlCount, queryModel.Paras);
            }

            return count;
        }

        /// <summary>
        /// 猫管家券核销列表导出任务用 - 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private QueryModel GetUseDetailListFilter(UseDetailExportParam request)
        {
            StringBuilder sql = new StringBuilder();
            DynamicParameters paras = new DynamicParameters();

            sql.Append($" where {nameof(CardVoucherInfo.OperatorMallID)} = @OperatorMallID ");
            paras.Add("@OperatorMallID", request.MallID);
            sql.Append($" and {nameof(CardVoucherInfo.OperatorShopID)} = @OperatorShopID ");
            paras.Add("@OperatorShopID", request.ShopID);
            sql.Append($" and {nameof(CardVoucherInfo.Verification)} = @Verification ");
            paras.Add("@Verification", request.Verification);
            sql.Append($" and {nameof(CardVoucherInfo.UseState)} = @UseState ");
            paras.Add("@UseState", UseCouponState.Used);

            #region 指定核销时间间隔
            if (request.OperatorTimeBegin.HasValue)
            {
                sql.Append($" and {nameof(CardVoucherInfo.OperatorTime)} >= @OperatorStartTime ");
                paras.Add("@OperatorStartTime", request.OperatorTimeBegin);
            }
            if (request.OperatorTimeEnd.HasValue)
            {
                sql.Append($" and {nameof(CardVoucherInfo.OperatorTime)} <= @OperatorEndTime ");
                paras.Add("@OperatorEndTime", request.OperatorTimeEnd);
            }
            #endregion

            return new QueryModel(sql.ToString(), paras);
        }

        #endregion
    }

    /// <summary>
    /// 查询对象
    /// </summary>
    public class QueryModel
    {
        public QueryModel(string sql, DynamicParameters paras)
        {
            this.Sql = sql;
            this.Paras = paras;
        }

        /// <summary>
        /// sql语句
        /// </summary>
        public string Sql { get; set; }

        /// <summary>
        /// sql语句中的占位符的值
        /// </summary>
        public DynamicParameters Paras { get; set; }
    }
}
