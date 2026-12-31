using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 卡券信息-异步仓储
    /// </summary>
    public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    {
        #region 初始化

        ///// <summary>
        ///// 表名
        ///// </summary>
        //private const string TableName = nameof(CardVoucherInfo);

        ///// <summary>
        ///// 日志记录-异步仓储
        ///// </summary>
        //private OperatingLogRepositoryAsync olra
        //{
        //    get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 券操作记录表-异步仓储
        ///// </summary>
        //private CouponOperatingRepositoryAsync coRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CouponOperatingRepositoryAsync>(); }
        //}

        #endregion

        #region 设置券的VCode

        /// <summary>
        /// 设置券的VCode
        /// </summary>
        /// <param name="cviID">券ID</param>
        /// <param name="vcode">VCode</param>
        /// <param name="centerVCode">券中心券码</param>
        /// <param name="batchNo">批次编号</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> SetVCode(long cviID, string vcode, string centerVCode, string batchNo)
        {
            //var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.ID), cviID));
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.ID), cviID), Filter.Eq(nameof(CardVoucherInfo.VCode), MongoDB.Bson.BsonNull.Value));
            var update = Update.Set(nameof(CardVoucherInfo.VCode), vcode).Set(x => x.PlatformVCode, vcode).Set(x => x.CenterVCode, centerVCode)
                .Set(x => x.BatchNO, batchNo)
                .Set(x => x.UpdateTime, DateTime.Now);
            return HandleCouponHelper.HandleCoupon(await FindOneAndUpdateAsync(filter, update));
        }

        #endregion

        //#region 给Vcode为Null的前50笔加上批次

        ///// <summary>
        ///// 给Vcode为Null的前50笔加上批次【Vcode服务使用】
        ///// </summary>
        ///// <returns></returns>
        //public async Task BatchVcodeIsNull(List<long> idlst)
        //{
        //    var update = Update.Set(nameof(CardVoucherInfo.BatchNO), System.Guid.NewGuid().ToString("N"));
        //    var filter = Filter.And(Filter.In(nameof(CardVoucherInfo.ID), idlst));
        //    await UpdateManyAsync(filter, update);

        //}

        //#endregion

        #region  获取Vcode为Null的券

        /// <summary>
        /// 获取Vcode为Null的券【Vcode服务使用】
        /// </summary>
        /// <param name="limitSize">数量</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetVcodeIsNull()
        {
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.VCode), MongoDB.Bson.BsonNull.Value));
            return HandleCouponHelper.HandleCouponList(await GetListAsync(filter: filter, limit: 50));
        }

        #endregion

        #region 券过期服务使用

        #region 获取即将过期的券【券过期服务使用】

        /// <summary>
        /// 获取即将过期的券【券过期服务使用】
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetExpiredCouponByIDs(List<long> ids, DateTime overdueTime)
        {
            var filter = GetFilterByExpired(ids, overdueTime);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.UserID).Include(x => x.CardVoucherRuleID)
                .Include(x => x.BussinessID).Include(x => x.PutInChannelID).Include(x => x.TraceID).Include(x => x.OverdueTime);

            return await GetListAsync(filter: filter, projection: projection, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 创建过期券查询条件
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="overdueTime"></param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherInfo> GetFilterByExpired(List<long> ids, DateTime overdueTime)
        {
            var filter = Filter.And(
                Filter.In(nameof(CardVoucherInfo.ID), ids),
                Filter.Eq(nameof(CardVoucherInfo.State), State.Normal),
                Filter.Eq(nameof(CardVoucherInfo.ReceiveState), ReceiveState.Receive),
                Filter.Eq(nameof(CardVoucherInfo.UseState), UseCouponState.Normal),
                Filter.Lte(nameof(CardVoucherInfo.OverdueTime), overdueTime));

            return filter;
        }

        #endregion

        #region 把券状态改为已过期【券过期服务使用】

        /// <summary>
        /// 把券状态改为已过期【券过期服务使用】
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns></returns>
        public async Task ExpiredCoupon(List<long> ids, DateTime overdueTime)
        {
            var filter = GetFilterByExpired(ids, overdueTime);
            var update = Update.Set(nameof(CardVoucherInfo.UseState), UseCouponState.Expire).Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now);
            await UpdateManyAsync(filter: filter, update: update);
        }

        #endregion

        #endregion

        #region 查询券详情集合
        /// <summary>
        /// 查询券详情集合-根据券ID
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetByIDList(List<long> idList)
        {
            var filter = Filter.And(Filter.In(nameof(CardVoucherInfo.ID), idList));
            return HandleCouponHelper.HandleCouponList(await GetListAsync(filter));
        }
        #endregion

        #region 根据商场ID与VCode查询卡券ID
        /// <summary>
        /// 根据商场ID与VCode查询卡券ID
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetCVIIDByVCode(long mallId, string vcode)
        {
            var filter = Filter.Where(x => x.VCode == vcode && (x.MallID == mallId || x.JoinMallIDList.Contains(mallId)));
            return HandleCouponHelper.HandleCoupon(await GetAsync(filter: filter));
        }
        #endregion

        #region 根据ID集合获取对应的券集合
        /// <summary>
        /// 根据ID集合获取对应的券集合
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByIDs(List<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection
                    .Include(nameof(CardVoucherInfo.UserID))
                    .Include(nameof(CardVoucherInfo.MallID))
                    .Include(nameof(CardVoucherInfo.ID))
                    .Include(nameof(CardVoucherInfo.Mobile))
                    .Include(nameof(CardVoucherInfo.NickName))
                    .Include(nameof(CardVoucherInfo.CardNo))
                    .Include(nameof(CardVoucherInfo.OverdueTime))
                    .Include(nameof(CardVoucherInfo.UseState))
                    .Include(nameof(CardVoucherInfo.VCode))
                    .Include(nameof(CardVoucherInfo.Name))
                    .Include(nameof(CardVoucherInfo.CAV2ID));
            return HandleCouponHelper.HandleCouponList(await GetListAsync(filter: filter, projection: projection, readPreference: ReadPreference.PrimaryPreferred));
        }

        /// <summary>
        /// 根据ID集合获取对应的券集合 发券成功后通知用户任务专用
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByIDs_Send(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.VCode)
                .Include(x => x.Name)
                .Include(x => x.Type)
                .Include(x => x.MallID)
                .Include(x => x.OverdueTime)
                .Include(x => x.EnableTime);
            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 根据券码获取对应券ID【内部功能使用】
        /// <summary>
        /// 根据券码获取对应券ID【内部功能使用】
        /// </summary>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public async Task<long> GetIDByVCode(string vcode)
        {
            var filter = Filter.Where(x => x.VCode == vcode);
            var projection = Projection.Include(x => x.ID);

            CardVoucherInfo coupon = await GetAsync(filter, projection);

            return (coupon != null ? coupon.ID : 0);
        }
        #endregion

        #region 直接作废一批指定的券【手动作废券功能专用】
        /// <summary>
        /// 直接作废一批指定的券【手动作废券功能专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vcodeList">券码集合</param>
        /// <returns></returns>
        public async Task UpdateByCouponInvalid(long mallID, IEnumerable<string> vcodeList)
        {
            var filter = Filter.Where(x => vcodeList.Contains(x.VCode) && x.MallID == mallID);
            var update = Update.Set(x => x.UseState, UseCouponState.GroupbuyCancel).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据一大批券码获取其对应的券基础ID【手动作废券功能专用】
        /// <summary>
        /// 根据一大批券码获取其对应的券基础ID【手动作废券功能专用】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="vcodeList"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetInvalidIdsByVCodes(long mallID, IEnumerable<string> vcodeList)
        {
            var filter = Filter.Where(x => vcodeList.Contains(x.VCode) && x.MallID == mallID);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.CouponCenterRuleID).Include(x => x.UserID);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 券上的适用商场变更 定时任务使用

        #region 获取指定的一批券模板发出去的券总数量【猫酷券】
        /// <summary>
        /// 获取指定的一批券模板发出去的券总数量
        /// </summary>
        /// <param name="cvrIDs">券模板ID集合</param>
        /// <returns></returns>
        public async Task<long> GetCountByCVRID(IEnumerable<long> cvrIDs)
        {
            //注：不能加MallID，是因为有索引命中的问题
            var filter = Filter.Where(x => cvrIDs.Contains(x.CardVoucherRuleID) && x.PlatformType == 1);
            return await CountAsync(filter);
        }
        #endregion

        #region 获取指定券模板对应的所有券ID
        /// <summary>
        /// 获取指定券模板对应的所有券ID
        /// </summary>
        /// <param name="cvrIDList">券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetIDsByCVRIDs(List<long> cvrIDList)
        {
            var filter = Filter.Where(x => cvrIDList.Contains(x.CardVoucherRuleID) && x.PlatformType == 1);
            var projection = Projection.Include(x => x.ID);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 变更指定券的适用商场数据
        /// <summary>
        /// 变更指定券的适用商场数据
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <param name="joinMallIDList">券适用商场ID集合</param>
        /// <returns></returns>
        public async Task UpdateJoinMallIDList(IEnumerable<long> ids, List<long> joinMallIDList)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.JoinMallIDList, joinMallIDList).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update);
        }
        #endregion

        #endregion

        #region 根据券ID获取起对应的券明细信息
        /// <summary>
        /// 根据券ID获取起对应的券明细信息
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetDetailByID(long groupID, long mallID, long shopID, long couponID)
        {
            var filter = Filter.Where(x => x.ID == couponID);
            if (groupID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (shopID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopID == shopID));
            }

            return HandleCouponHelper.HandleCoupon(await GetAsync(filter));
        }
        #endregion

        /// <summary>
        /// 查询券详情集合-根据券码【后台券核销查询专用】
        /// 注：因为后台券核销会在核销后立刻查询，所以此处改为查主库
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByVCodeListForMpUse(List<string> vcodeList)
        {
            var filter = Filter.And(Filter.In(nameof(CardVoucherInfo.VCode), vcodeList));
            return HandleCouponHelper.HandleCouponList(await GetListAsync(filter, readPreference: ReadPreference.PrimaryPreferred));
        }


        /// <summary>
        /// 使用券【临时为刷数据工具提供服务】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallName"></param>
        /// <param name="vcode"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> UseByConsole(long mallID, string mallName, string vcode)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.VCode == vcode && x.PlatformType == 6);

            var update = Update
                .Set(x => x.OperatorMallID, mallID)
                .Set(x => x.OperatorMallName, mallName)
                .Set(x => x.OperatorID, 1)
                .Set(x => x.OperatorName, "云闪付")
                .Set(x => x.OperatorTime, DateTime.Now)
                .Set(x => x.VerificationSource, (CouponChangeChannelV2)56)
                .Set(x => x.UseState, UseCouponState.Used)
                .Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
    }
}
