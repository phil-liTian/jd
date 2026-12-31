using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.TS.Repository.Coupon
{
    /// <summary>
    /// 券信息-异步仓储
    /// </summary>
    public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    {
        #region 根据ID集合获取其对应的券信息数据集合【发券接口后续步骤补全接口专用】
        /// <summary>
        /// 根据ID集合获取其对应的券信息数据集合【发券接口后续步骤补全接口专用】
        /// </summary>
        /// <param name="couponIDList">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByFollowUp(List<long> couponIDList)
        {
            var filter = Filter.Where(x => couponIDList.Contains(x.ID));
            var projection = Projection
                .Include(x => x.ID)
                .Include(x => x.CouponCenterRuleID)
                .Include(x => x.CardVoucherRuleID)
                .Include(x => x.MallID)
                .Include(x => x.MallName)
                .Include(x => x.GroupID)
                .Include(x => x.UserID)
                .Include(x => x.SendShopID)
                .Include(x => x.SendType)
                .Include(x => x.CreateTime)
                .Include(x => x.Verification)
                .Include(x => x.OperatorMallID)
                .Include(x => x.OperatorMallName)
                .Include(x => x.OperatorShopID)
                .Include(x => x.OverdueTime)
                .Include(x => x.IsExpireMsg)
                .Include(x => x.UseState)
                .Include(x => x.PutInChannelID)
                .Include(x => x.BussinessID)
                .Include(x => x.TraceID)
                .Include(x => x.Type)
                .Include(x => x.CAV2ID);

            return await GetListAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 用户信息补全
        /// <summary>
        /// 用户信息补全
        /// </summary>
        /// <param name="id">券ID</param>
        /// <param name="nickName">用户昵称</param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="cardNo">会员卡号</param>
        /// <returns></returns>
        public async Task UserInfoCompletion(long id, string nickName, string mobile, string cardNo)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update
                .Set(x => x.NickName, nickName)
                .Set(x => x.Mobile, mobile)
                .Set(x => x.CardNo, cardNo)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 根据ID查询其对应券详情
        /// <summary>
        /// 根据ID查询其对应券详情
        /// </summary>
        /// <param name="id">券ID</param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            return await GetAsync(filter);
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

        #region  获取Vcode为Null的券

        /// <summary>
        /// 获取Vcode为Null的券【Vcode服务使用】
        /// </summary>
        /// <param name="limitSize">数量</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetVcodeIsNull()
        {
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.VCode), MongoDB.Bson.BsonNull.Value));
            return await GetListAsync(filter: filter, limit: 50);
        }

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
            return await FindOneAndUpdateAsync(filter, update);
        }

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
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 根据ID集合获取对应的券集合【发券成功后通知用户任务专用】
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

        /// <summary>
        /// 根据ID集合获取对应的券集合【券定时过期任务专用】
        /// </summary>
        /// <param name="ids">券ID集合</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByIDs_Expire(List<long> ids)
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
                    .Include(nameof(CardVoucherInfo.Name));
            return await GetListAsync(filter: filter, projection: projection, readPreference: ReadPreference.PrimaryPreferred);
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
                .Include(x => x.BussinessID).Include(x => x.PutInChannelID).Include(x => x.TraceID).Include(x => x.OverdueTime).Include(x => x.PutInChannelID);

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
    }
}
