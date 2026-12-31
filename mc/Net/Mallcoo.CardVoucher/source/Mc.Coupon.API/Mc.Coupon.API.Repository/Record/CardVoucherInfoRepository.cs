using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券信息-异步仓储
    /// </summary>
    public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    {
        #region 新增券信息
        /// <summary>
        /// 新增券信息
        /// </summary>
        /// <param name="cvi">卡券信息实体</param>
        /// <returns></returns>
        public async Task Add(CardVoucherInfo cvi)
        {
            await InsertAsync(cvi, WriteConcern.Acknowledged);
        }
        #endregion

        #region 根据券码批量将券状态从“未领取”变更为“已领取”
        /// <summary>
        /// 根据券码批量将券状态从“未领取”变更为“已领取”
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vCodeList">券码集合</param>
        /// <returns></returns>
        public async Task ReceiveByVCode(long mallID, List<string> vCodeList)
        {
            var filter = Filter.Where(x => x.MallID == mallID && vCodeList.Contains(x.VCode) && x.ReceiveState == ReceiveState.NotReceive);
            var update = Update.Set(x => x.ReceiveState, ReceiveState.Receive).Set(x => x.ReceiveTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改领取状态

        /// <summary>
        /// 修改领取状态
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <param name="receiveState">领取状态</param>
        /// <returns></returns>
        public Task UpdateReceiveState(List<long> idList, ReceiveState receiveState)
        {
            var filter = Filter.And(
                Filter.In(nameof(CardVoucherInfo.ID), idList),
                Filter.Eq(nameof(CardVoucherInfo.ReceiveState), (receiveState == ReceiveState.Receive ? ReceiveState.NotReceive : ReceiveState.NotReceive)));
            var update = Update.Set(nameof(CardVoucherInfo.ReceiveState), receiveState)
                .Set(nameof(CardVoucherInfo.ReceiveTime), DateTime.Now).Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 批量检查是否已经发送过[发券接口专用]
        /// <summary>
        /// 检查是否已经发送过[发券接口专用]
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userIDList">用户ID集合</param>
        /// <param name="traceIDList">追踪ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> BatchCheckSend(long mallID, List<SendCoupon_UserInfo> sendUserInfoList)
        {
            #region 单张券查询条件拼接
            var filter = Filter.Empty;
            bool isFirst = true;
            foreach (var sendUserInfo in sendUserInfoList)
            {
                if (isFirst)
                {
                    filter = Filter.Where(x => x.UserID == sendUserInfo.UserID && x.TraceID == sendUserInfo.TraceID && x.MallID == mallID);
                }
                else
                {
                    filter = Filter.Or(filter, Filter.Where(x => x.UserID == sendUserInfo.UserID && x.TraceID == sendUserInfo.TraceID && x.MallID == mallID));
                }
                isFirst = false;
            }
            #endregion

            return HandleCouponList(await GetListAsync(filter, projection: GetProjectionByCheckSend(), readPreference: ReadPreference.PrimaryPreferred));
        }

        /// <summary>
        /// 检查是否已经发送过[发券接口专用]
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sendUserInfo"></param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> CheckSend(long mallID, SendCoupon_UserInfo sendUserInfo)
        {
            var filter = Filter.Where(x => x.UserID == sendUserInfo.UserID && x.TraceID == sendUserInfo.TraceID && x.MallID == mallID);

            return HandleCoupon(await GetAsync(filter, projection: GetProjectionByCheckSend(), readPreference: ReadPreference.PrimaryPreferred));
        }

        /// <summary>
        /// 获取检查是否已经发送过返回数据Projection
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CardVoucherInfo> GetProjectionByCheckSend()
        {
            return Projection
                .Include(x => x.ID)
                .Include(x => x.MallID)
                .Include(x => x.UserID)
                .Include(x => x.TraceID)
                .Include(x => x.CardVoucherRuleID)
                .Include(x => x.PutInCouponManageID)
                .Include(x => x.VCode)
                .Include(x => x.EnableTime)
                .Include(x => x.OverdueTime)
                .Include(x => x.BussinessID);
        }
        #endregion

        #region 设置券的VCode

        /// <summary>
        /// 设置券的VCode（UpdateOne）
        /// 没必要用FindOneAndUpdate，会拖慢数据处理速度
        /// </summary>
        /// <param name="cviID">券ID</param>
        /// <param name="vcode">VCode</param>
        /// <param name="centerVCode">券中心券码</param>
        /// <returns></returns>
        public async Task SedVCode_UpdateOne(long cviID, string vcode, string centerVCode)
        {
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.ID), cviID));
            var update = Update.Set(nameof(CardVoucherInfo.VCode), vcode).Set(x => x.PlatformVCode, vcode).Set(x => x.CenterVCode, centerVCode).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #region 更新券的CAV2ID
        /// <summary>
        /// 更新券的CAV2ID
        /// </summary>
        /// <param name="cviID">券ID</param>
        /// <param name="cav2ID">新的CAV2ID</param>
        /// <returns></returns>
        public async Task UpdateCAV2ID(long cviID, long newCav2ID, List<long> cav2IdHis)
        {
            var filter = Filter.Where(x => x.ID == cviID);
            var update = Update.Set(x => x.CAV2ID, newCav2ID).Set(x => x.CAV2IDHis, cav2IdHis).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 废弃券
        /// <summary>
        /// 废弃券
        /// </summary>
        /// <param name="cviIDList">券ID</param>
        /// <returns></returns>
        public Task Abandoned(List<long> cviIDList)
        {
            var filter = Filter.In(nameof(CardVoucherInfo.ID), cviIDList);
            return this.DeleteManyAsync(filter);
        }

        #endregion

        #region 核销

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> Use(CardVoucherInfo param)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(CardVoucherInfo.ID), param.ID),
                Filter.Eq(nameof(CardVoucherInfo.State), State.Normal),
                Filter.Eq(nameof(CardVoucherInfo.ReceiveState), ReceiveState.Receive));
            filter = GetUseStateFilter(filter, UseCouponState.Normal);
            var update = Update
                .Set(nameof(CardVoucherInfo.OperatorMallID), param.OperatorMallID)
                .Set(nameof(CardVoucherInfo.OperatorMallName), param.OperatorMallName)
                .Set(nameof(CardVoucherInfo.OperatorShopID), param.OperatorShopID)
                .Set(nameof(CardVoucherInfo.OperatorShopName), param.OperatorShopName)

                .Set(nameof(CardVoucherInfo.ShopCompenScale), param.ShopCompenScale)
                .Set(nameof(CardVoucherInfo.IsShopCompenScaleSet), param.IsShopCompenScaleSet)

                .Set(nameof(CardVoucherInfo.OperatorID), param.OperatorID)
                .Set(nameof(CardVoucherInfo.OperatorName), param.OperatorName)
                .Set(nameof(CardVoucherInfo.OperatorTime), DateTime.Now)
                .Set(nameof(CardVoucherInfo.VerificationSource), param.VerificationSource)
                .Set(nameof(CardVoucherInfo.POSID), param.POSID)
                .Set(nameof(CardVoucherInfo.TradeSerialNo), param.TradeSerialNo)
                .Set(nameof(CardVoucherInfo.OrderNo), param.OrderNo)
                .Set(nameof(CardVoucherInfo.ThirdOperator), param.ThirdOperator)
                .Set(nameof(CardVoucherInfo.OrderAmount), param.OrderAmount)
                .Set(nameof(CardVoucherInfo.UseState), UseCouponState.Used)
                .Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);

            return HandleCoupon(await FindOneAndUpdateAsync(filter, update));
        }

        #endregion

        #region 撤销核销

        /// <summary>
        /// 取消核销
        /// </summary>
        /// <param name="cviIDList"></param>
        /// <returns></returns>
        public Task CancelUse(List<long> cviIDList)
        {
            var filter = Filter.And(
                Filter.In(nameof(CardVoucherInfo.ID), cviIDList),
                Filter.Eq(nameof(CardVoucherInfo.UseState), UseCouponState.Used),
                Filter.Eq(nameof(CardVoucherInfo.State), State.Normal),
                Filter.Eq(nameof(CardVoucherInfo.ReceiveState), ReceiveState.Receive));
            var update = Update.Set(nameof(CardVoucherInfo.UseState), UseCouponState.Normal).Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 冻结/解冻 单张卡券
        /// <summary>
        /// 冻结/解冻 单张卡券
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="couponID">券ID</param>
        /// <param name="isFreeze">是否冻结</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> SingleFreezeAndThaw(long mallID, long couponID, bool isFreeze)
        {
            List<UseCouponState> ucsListForThaw = new List<UseCouponState>() { UseCouponState.Normal, UseCouponState.Expire };

            var filter = Filter.And(
                Filter.Eq(nameof(CardVoucherInfo.ID), couponID),
                Filter.Eq(nameof(CardVoucherInfo.MallID), mallID),
                Filter.In(nameof(CardVoucherInfo.UseState), ucsListForThaw),
                Filter.Eq(nameof(CardVoucherInfo.State), isFreeze ? State.Normal : State.Freezed));//冻结或解冻

            //设置修改内容
            var update = Update.Set(nameof(CardVoucherInfo.State), isFreeze ? State.Freezed : State.Normal)
                .Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            //执行修改
            return await FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        /// <summary>
        /// 通过商场ID+券码集合查询票券【接口专用】
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetMallAnVCodeList(List<CouponInfo_CancelVerifiParam> param)
        {
            var filter = Filter.Empty;
            int i = 0;

            foreach (var item in param)
            {
                if (i == 0)
                {
                    filter = Filter.Where(x => x.VCode == item.VCode && (x.MallID == item.MallID || x.JoinMallIDList.Contains(item.MallID)));
                }
                else
                {
                    filter = Filter.Or(filter, Filter.Where(x => x.VCode == item.VCode && (x.MallID == item.MallID || x.JoinMallIDList.Contains(item.MallID))));
                }
                i++;
            }

            return HandleCouponList(await GetListAsync(filter));
        }

        #region 查询券详情集合

        /// <summary>
        /// 查询券详情集合
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetByIDList(IEnumerable<long> idList)
        {
            var filter = Filter.And(Filter.In(nameof(CardVoucherInfo.ID), idList));
            return HandleCouponList(await GetListAsync(filter));
        }

        #endregion

        /// <summary>
        /// 修改券使用状态[取消核销接口专用]
        /// </summary>
        /// <param name="CVIID">券DI</param>
        /// <param name="UseState">使用状态</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> UpdateUseState_API(long CVIID, UseCouponState UseState)
        {
            var update = Update.Set(nameof(CardVoucherInfo.UseState), UseState).Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            var filter = Filter.And(
                Filter.Eq(nameof(CardVoucherInfo.ID), CVIID),
                Filter.Eq(nameof(CardVoucherInfo.UseState), UseCouponState.Used),
                Filter.Eq(nameof(CardVoucherInfo.State), State.Normal));

            switch (UseState)
            {
                case UseCouponState.Normal:
                    filter = Filter.And(filter, Filter.Gt(nameof(CardVoucherInfo.OverdueTime), DateTime.Now));
                    break;
                case UseCouponState.Expire:
                    filter = Filter.And(filter, Filter.Lt(nameof(CardVoucherInfo.OverdueTime), DateTime.Now));
                    break;
                default:
                    return null;
            }

            var result = await this.FindOneAndUpdateAsync(filter, update);
            return HandleCoupon(result);
        }

        /// <summary>
        /// 修改撤销次数[券撤销核销接口专用]
        /// </summary>
        /// <param name="cviID"></param>
        /// <returns></returns>
        public async Task UpdateCancelCount(long cviID)
        {
            var filter = Filter.Eq(nameof(CardVoucherInfo.ID), cviID);
            var update = Update.Inc(nameof(CardVoucherInfo.CancelCount), 1).Set(x => x.UpdateTime, DateTime.Now);
            HandleCoupon(await FindOneAndUpdateAsync(filter: filter, update: update));
        }

        #region 卡券领取撤销接口,更新状态为团购撤销

        /// <summary>
        /// 卡券领取撤销接口,更新状态为领取撤销[券领取撤销接口专用]
        /// </summary>
        /// <param name="id">券ID</param>
        /// <param name="state">券状态</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> CouponGetCancelUpdateState(long id, CardVoucher.Enum.State state)
        {
            var update = Update.Set(nameof(CardVoucherInfo.UseState), UseCouponState.GroupbuyCancel).Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            var filter = Filter.And(
                Filter.Eq(nameof(CardVoucherInfo.ID), id),
                Filter.Eq(nameof(CardVoucherInfo.State), state),
                Filter.Ne(nameof(CardVoucherInfo.UseState), UseCouponState.Used),
                Filter.Ne(nameof(CardVoucherInfo.UseState), UseCouponState.Donation),
                Filter.Ne(nameof(CardVoucherInfo.UseState), UseCouponState.GroupbuyCancel));
            return HandleCoupon(await FindOneAndUpdateAsync(filter, update));
        }

        #endregion

        #region 卡券领取撤销接口回滚

        /// <summary>
        /// 卡券领取撤销接口回滚
        /// </summary>
        /// <returns></returns>
        public async Task CouponGetCancelRoolBack(long id, UseCouponState useState)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update
                .Set(nameof(CardVoucherInfo.State), State.Normal)
                .Set(nameof(CardVoucherInfo.UseState), useState)
                .Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            await UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #region 根据VCode获取券ID
        /// <summary>
        /// 根据VCode获取券ID
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="vCode">券码</param>
        /// <returns></returns>
        public async Task<long> GetIDByVCode(long mid, string vCode)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.VCode == vCode);
            var projection = Projection.Include(x => x.ID);

            var result = await GetAsync(filter: filter, projection: projection);
            if (result != null)
            {
                return result.ID;
            }
            return 0;
        }
        #endregion

        #region 获取需要作废的券信息【券作废接口专用】
        /// <summary>
        /// 获取需要作废的券信息【券作废接口专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="businessIDs">三级渠道ID集合</param>
        /// <param name="vCodes">券码集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListForCancel(long mallID, long userID, List<string> businessIDs, List<string> vCodes)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            //注：单独拿出UserID是为了兼容券转赠
            if (userID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.UserID == userID));
            }

            if (businessIDs != null && businessIDs.Count() > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => businessIDs.Contains(x.BussinessID)));
            }
            if (vCodes != null && vCodes.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => vCodes.Contains(x.VCode)));
            }
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.CardVoucherRuleID)
                .Include(x => x.State)
                .Include(x => x.UseState)
                .Include(x => x.PutInCouponManageID)
                .Include(x => x.BussinessID)
                .Include(x => x.VCode)
                .Include(x => x.UserID)
                .Include(x => x.CreateTime)
                .Include(x => x.Name)
                .Include(x => x.Type);

            return HandleCouponList(await GetListAsync(filter, limit: 999, projection: projection));
        }
        #endregion

        #region 获取需要核销的券信息集合【核销接口专用】
        /// <summary>
        /// 获取需要核销的券信息集合【核销接口专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vCodes">券码集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListForUse(long mallID, IEnumerable<string> vCodes)
        {
            //设置查询条件
            var cviFilter = Filter.Where(x => vCodes.Contains(x.VCode) && x.JoinMallIDList.Contains(mallID));

            //设置需要返回的字段
            var cviProjection = Projection
                .Include(nameof(CardVoucherInfo.ID))
                .Include(nameof(CardVoucherInfo.MallID))
                .Include(nameof(CardVoucherInfo.UseState))
                .Include(nameof(CardVoucherInfo.State))
                .Include(nameof(CardVoucherInfo.CardVoucherRuleID))
                .Include(nameof(CardVoucherInfo.CouponCenterRuleID))
                .Include(nameof(CardVoucherInfo.ReceiveState))
                .Include(nameof(CardVoucherInfo.EnableTime))
                .Include(nameof(CardVoucherInfo.OverdueTime))
                .Include(nameof(CardVoucherInfo.ThirdOperator))
                .Include(nameof(CardVoucherInfo.TradeSerialNo))
                .Include(nameof(CardVoucherInfo.UserID))
                .Include(nameof(CardVoucherInfo.VCode))
                .Include(nameof(CardVoucherInfo.OperatorTime))
                .Include(nameof(CardVoucherInfo.OrderNo))
                .Include(nameof(CardVoucherInfo.POSID))
                .Include(nameof(CardVoucherInfo.Verification))
                .Include(nameof(CardVoucherInfo.Type))
                .Include(nameof(CardVoucherInfo.Name))
                .Include(nameof(CardVoucherInfo.NickName))
                .Include(nameof(CardVoucherInfo.OperatorID))
                .Include(nameof(CardVoucherInfo.OperatorName))
                .Include(nameof(CardVoucherInfo.PutInChannelID))
                .Include(nameof(CardVoucherInfo.ThirdPartyID))
                .Include(nameof(CardVoucherInfo.ThirdPartyItemID))
                .Include(nameof(CardVoucherInfo.BussinessID))
                .Include(nameof(CardVoucherInfo.TraceID))
                .Include(nameof(CardVoucherInfo.VerifiRuleVersionID))
                .Include(nameof(CardVoucherInfo.IsCompensation))
                .Include(nameof(CardVoucherInfo.IsCompenScale))
                .Include(nameof(CardVoucherInfo.CAV2ID))
                .Include(nameof(CardVoucherInfo.IsShopCompenScaleSet));

            return HandleCouponList(await GetListAsync(filter: cviFilter, projection: cviProjection));
        }
        #endregion

        #region 券转赠
        /// <summary>
        /// 券转赠
        /// </summary>
        /// <param name="couponID">券ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> Donation(long couponID, long userID)
        {
            var filter = Filter.Where(x => x.ID == couponID && x.State == State.Normal && x.ReceiveState == ReceiveState.Receive);
            filter = GetUseStateFilter(filter, UseCouponState.Normal);
            var update = Update.Set(x => x.UserID, userID)
                .Set(x => x.UserName, null)
                .Set(x => x.NickName, null)
                .Set(x => x.Mobile, null)
                .Set(x => x.CardNo, null)
                .Set(x => x.UpdateTime, DateTime.Now);
            return HandleCoupon(await FindOneAndUpdateAsync(filter, update));
        }
        #endregion

        #region 根据券ID或券码获取券基本信息【内部使用】
        /// <summary>
        /// 根据券ID获取券基本信息【内部使用】
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetByUserAndIdOrVCode(long userID, long couponID, string vcode)
        {
            var filter = Filter.Where(x => x.UserID == userID);
            if (couponID > 0)
            {
                filter = filter & Filter.Where(x => x.ID == couponID);
            }
            else
            {
                filter = filter & Filter.Where(x => x.VCode == vcode);
            }
            var projection = Projection.Exclude(x => x.CreateTime).Exclude(x => x.UpdateTime);
            return HandleCoupon(await GetAsync(filter, projection));
        }
        #endregion
        #region 根据传入券码获取对应券数据【CheckVCode接口专用】
        /// <summary>
        /// 根据传入券码获取对应券数据【CheckVCode接口专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetForCheckVCode(long mallID, string vcode)
        {
            var filter = Filter.Where(x => x.VCode == vcode && x.JoinMallIDList.Contains(mallID));
            var projection = GetProjectionForCheckVCode();
            return HandleCoupon(await GetAsync(filter, projection));
        }

        /// <summary>
        /// 根据券模板批量获取用户对应的券数据集合【CheckVCode接口专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="platformType">平台类别</param>
        /// <param name="limit">获取的数据量限制</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListForCheckVCode(long mallID, long userID, long cvrID, int platformType, int limit)
        {
            var filterForParams = Filter.Where(x => x.UserID == userID && x.JoinMallIDList.Contains(mallID) && x.CardVoucherRuleID == cvrID
            && x.PlatformType == platformType);
            var filterForBase = Filter.Where(x => x.State == State.Normal && x.ReceiveState == ReceiveState.Receive);
            filterForBase = GetUseStateFilter(filterForBase, UseCouponState.Normal);
            var filter = Filter.And(filterForParams, filterForBase);

            var project = GetProjectionForCheckVCode();

            //优先返回即将过期的可核销券
            var sort = Sort.Ascending(x => x.OverdueTime);

            return HandleCouponList(await GetListAsync(filter, project, sort: sort, limit: limit));
        }

        /// <summary>
        /// 根据传入券码获取对应券数据的Projection【CheckVCode接口专用】
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CardVoucherInfo> GetProjectionForCheckVCode()
        {
            var projection = Projection
                .Include(nameof(CardVoucherInfo.ID))
                .Include(nameof(CardVoucherInfo.VCode))
                .Include(nameof(CardVoucherInfo.CardVoucherRuleID))
                .Include(nameof(CardVoucherInfo.UseState))
                .Include(nameof(CardVoucherInfo.State))
                .Include(nameof(CardVoucherInfo.UserID))
                .Include(nameof(CardVoucherInfo.NickName))
                .Include(nameof(CardVoucherInfo.Mobile))
                .Include(nameof(CardVoucherInfo.EnableTime))
                .Include(nameof(CardVoucherInfo.OverdueTime))
                .Include(nameof(CardVoucherInfo.ReceiveState))
                .Include(nameof(CardVoucherInfo.VerifiRuleVersionID))
                .Include(nameof(CardVoucherInfo.IsCompensation))
                .Include(nameof(CardVoucherInfo.IsCompenScale))
                .Include(nameof(CardVoucherInfo.OperatorName))
                .Include(nameof(CardVoucherInfo.CAV2ID))
                .Include(nameof(CardVoucherInfo.IsShopCompenScaleSet));

            return projection;
        }
        #endregion



        #region 【券合并接口专用（Merge）】
        /// <summary>
        /// 获取老用户的所有券的基本信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByOldUserID(MergeParam request)
        {
            //设置需要返回的字段
            var projection = Projection.Include(nameof(CardVoucherInfo.ID)).Include(nameof(CardVoucherInfo.CardVoucherRuleID));
            //设置查询条件
            var cviFilter_Get = Filter.And(Filter.Eq(nameof(CardVoucherInfo.MallID), request.MallID), Filter.Eq(nameof(CardVoucherInfo.UserID), request.OldUserID));
            //获取当前用户的券
            return await GetListAsync(cviFilter_Get, projection, limit: 9999);
        }

        /// <summary>
        /// 合并当前用户所有的券
        /// </summary>
        /// <param name="request"></param>
        /// <param name="couponIds"></param>
        /// <returns></returns>
        public async Task Merge(MergeParam request, IEnumerable<long> couponIds)
        {
            //设置修改数据
            var update = Update
                .Set(nameof(CardVoucherInfo.UserID), request.NewUserID)
                //.Set(nameof(CardVoucherInfo.UserName), request.UserName)
                //.Set(nameof(CardVoucherInfo.NickName), request.NickName)
                //.Set(nameof(CardVoucherInfo.CardNo), request.CardNo)
                //.Set(nameof(CardVoucherInfo.Mobile), request.Mobile)
                .Set(nameof(CardVoucherInfo.OriginalUID), request.OldUserID)
                .Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            if (!string.IsNullOrEmpty(request.UserName))
            {
                update = update.Set(nameof(CardVoucherInfo.UserName), request.UserName);
            }
            if (!string.IsNullOrEmpty(request.NickName))
            {
                update = update.Set(nameof(CardVoucherInfo.NickName), request.NickName);
            }
            if (!string.IsNullOrEmpty(request.CardNo))
            {
                update = update.Set(nameof(CardVoucherInfo.CardNo), request.CardNo);
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                update = update.Set(nameof(CardVoucherInfo.Mobile), request.Mobile);
            }

            //设置查询条件
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.MallID), request.MallID), Filter.In(nameof(CardVoucherInfo.ID), couponIds));
            //合并当前用户的券
            await UpdateManyAsync(filter, update);
        }
        #endregion


        #region 券表通用的使用状态查询条件拼接
        /// <summary>
        /// 券表通用的使用状态查询条件拼接
        /// </summary>
        /// <param name="filter">原始查询条件</param>
        /// <param name="useState">券使用状态</param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherInfo> GetUseStateFilter(FilterDefinition<CardVoucherInfo> filter, UseCouponState? useState)
        {
            if (!useState.HasValue || useState == UseCouponState.None)
            {
                return filter;
            }

            //券使用状态查询
            var useFilter = Filter.Empty;
            switch (useState)
            {
                case UseCouponState.Normal: //未使用券的应该要未到过期时间
                    /**
                    * 未使用的券只有一种情况
                    * 1. 已处于未使用，且未到过期时间
                    */
                    useFilter = Filter.Where(x => x.UseState == UseCouponState.Normal && x.OverdueTime > DateTime.Now);
                    break;
                case UseCouponState.Expire: //已过期的券应该是处于已过期状态或未使用
                    /**
                    * 已过期的券有两种情况
                    * 1. 已处于过期状态
                    * 2. 处于未使用但是到了过期时间
                    */
                    useFilter = Filter.Where(x => x.UseState == UseCouponState.Expire || x.UseState == UseCouponState.Normal && x.OverdueTime <= DateTime.Now);
                    break;
                default:
                    useFilter = Filter.Where(x => x.UseState == useState);
                    break;
            }

            if (filter == null || filter == Filter.Empty)
            {
                filter = useFilter;
            }
            else
            {
                filter = filter & useFilter;
            }

            return filter;
        }
        #endregion

        #region 券表通用的使用状态处理
        /// <summary>
        /// 券表通用的使用状态处理【单条】
        /// </summary>
        /// <param name="coupon"></param>
        /// <returns></returns>
        private CardVoucherInfo HandleCoupon(CardVoucherInfo coupon)
        {
            if (coupon == null)
            {
                return coupon;
            }

            coupon.UseState = CouponBusiness.GetExpireState(coupon.UseState, coupon.OverdueTime);
            return coupon;
        }

        /// <summary>
        /// 券表通用的使用状态处理【多条】
        /// </summary>
        /// <param name="couponList">券实体集合</param>
        /// <returns></returns>
        private List<CardVoucherInfo> HandleCouponList(List<CardVoucherInfo> couponList)
        {
            if (couponList == null || couponList.Count == 0)
            {
                return couponList;
            }

            foreach (var coupon in couponList)
            {
                coupon.UseState = CouponBusiness.GetExpireState(coupon.UseState, coupon.OverdueTime);
            }

            return couponList;
        }
        #endregion
    }
}
