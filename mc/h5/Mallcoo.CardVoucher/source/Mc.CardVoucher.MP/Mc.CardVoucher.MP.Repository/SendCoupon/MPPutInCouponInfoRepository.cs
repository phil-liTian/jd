using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 后台发券详情表-异步仓储
    /// </summary>
    public class MPPutInCouponInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<MPPutInCouponInfo, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(MPPutInCouponInfo);

        #endregion

        /// <summary>
        /// 查询cvrID是否存在
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券ID</param>
        /// <param name="cvrid">cvrid</param>
        /// <returns></returns>
        public async Task<long> GetPutInfoCount(long mallId, long mpPicRid, long cvrid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mpPicRid) & Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherRuleID), cvrid);
            return await base.CountAsync(filter: filter);
        }

        /// <summary>
        /// 获取后台发券详细
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券模板ID</param>
        /// <returns></returns>
        public async Task<List<MPPutInCouponInfo>> GetPutInfoList(long mallId, long mpPicRid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mpPicRid);
            return await base.GetListAsync(filter: filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 获取后台发券详细统计量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券模板ID</param>
        /// <returns></returns>
        public async Task<long> GetPutInfoListCount(long mallId, long mpPicRid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mpPicRid);
            var filter1 = Filter.Or(Filter.Eq(nameof(MPPutInCouponInfo.Rank), 0), Filter.Eq(nameof(MPPutInCouponInfo.Rank), 1));
            filter = Filter.And(filter, filter1);
            return await base.CountAsync(filter: filter);
        }

        /// <summary>
        /// 获取后台发券详细
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mpPicRid">后台发券模板ID</param>
        /// <returns></returns>
        public async Task<int> GetMaxRank(long mallId, long mpPicRid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mpPicRid);
            var selEntity = await base.GetAsync(filter: filter, sort: Sort.Descending(nameof(MPPutInCouponInfo.Rank)));
            if (selEntity != null)
            {
                return (selEntity.Rank + 1);
            }
            else
            {
                return 1;
            }
        }

        /// <summary>
        /// 根据CVRID删除数据
        /// </summary>
        /// <param name="cvrId">券模板ID</param>
        /// <returns></returns>
        public async Task DelInfoByCVRID(long cvrId, long mallID, long mppicrid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrid) & Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherRuleID), cvrId);
            //var filter = Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherRuleID), cvrId);
            var findEn = await base.GetAsync(filter: filter);
            bool isDel = true;
            if (findEn != null && (findEn.Rank == 0 || findEn.Rank == 1))
            {
                //把最大的rank修改为1
                var filter1 = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrid);
                var findMaxRankEn = await base.GetAsync(filter: filter1, sort: Sort.Descending(x => x.Rank));
                if (findMaxRankEn != null && findMaxRankEn.Rank != findEn.Rank)
                {
                    await ModifyInfoByMpID(mallId: mallID, mppicrid: mppicrid, rankBefore: findMaxRankEn.Rank, rankAfter: 1);
                }
                else
                {
                    isDel = false;
                }
            }
            if (isDel)
            {
                await base.DeleteManyAsync(filter: filter);
            }
            else
            {
                var update = Update.Set(nameof(MPPutInCouponInfo.CardVoucherRuleID), 0);
                await base.UpdateManyAsync(filter: filter, update: update);
            }
        }

        /// <summary>
        /// 通过相关参数修改排序信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mppicrid"></param>
        /// <param name="rankBefore"></param>
        /// <param name="rankAfter"></param>
        /// <returns></returns>
        public async Task ModifyInfoByMpID(long mallId, long mppicrid, int rankBefore, int rankAfter)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrid) & Filter.Eq(nameof(MPPutInCouponInfo.Rank), rankBefore);
            var update = Update.Set(nameof(MPPutInCouponInfo.Rank), rankAfter);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        #region 修改详细的模板ID
        /// <summary>
        /// 通过ID修改模板ID
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="cvrId">卡券模板ID</param>
        /// <returns></returns>
        public async Task<bool> ModifyCVRIDByID(string id, long cvrId, int rank = 1)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.ID), id);
            var update = Update.Set(nameof(MPPutInCouponInfo.CardVoucherRuleID), cvrId).Set(nameof(MPPutInCouponInfo.Rank), rank);
            var findEn = await this.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mpcrid"></param>
        /// <returns></returns>
        public async Task DelOtherInfo(long mallId, long mpcrid)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallId) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mpcrid) &
                Filter.Ne(nameof(MPPutInCouponInfo.Rank), 0) & Filter.Ne(nameof(MPPutInCouponInfo.Rank), 1);
            await base.DeleteManyAsync(filter: filter);
        }

        /// <summary>
        /// 获取用户数量
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<long> CountUser(long mallID, long id)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), id);
            var filter1 = Filter.Or(Filter.Eq(nameof(MPPutInCouponInfo.Rank), 0), Filter.Eq(nameof(MPPutInCouponInfo.Rank), 1));
            filter = Filter.And(filter, filter1);
            return await base.CountAsync(filter: filter, readPreference: ReadPreference.Primary);
            //var list= await base.GetListAsync(filter: filter);
            //return list.Count;
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="idList">集合</param>
        /// <returns></returns>
        public async Task<List<MPPutInCouponInfo>> GetListByIdList(List<string> idList)
        {
            var filter = Filter.In(nameof(MPPutInCouponInfo.ID), idList);
            return await base.GetListAsync(filter: filter);
        }

        #endregion 

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public Task AddList(List<MPPutInCouponInfo> entityList)
        {
            return this.InsertBatchAsync(entityList, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddList_Async(List<MPPutInCouponInfo> entityList)
        {
            await base.InsertBatchAsync(entityList);
        }

        #endregion

        #region 后台分页查询发券详情集合

        /// <summary>
        /// 后台分页查询发券详情集合
        /// </summary>
        /// <param name="entity">后台发券详情实体</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="SelecEnableNull">是否查询启用等于Null的数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<MPPutInCouponInfo>, long>> GetByMPPutInCouponInfoPageList(MPPutInCouponInfo entity, int pageSize = 10, int pageIndex = 1, bool selecEnableNull = false)
        {
            //取得查询条件
            var filter = GetSelectWhere(entity, selecEnableNull);
            filter = Filter.And(filter, Filter.Or(Filter.Eq(nameof(MPPutInCouponInfo.Rank), 1), Filter.Eq(nameof(MPPutInCouponInfo.Rank), 0)));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter, readPreference: ReadPreference.Primary);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip, readPreference: ReadPreference.Primary);

            return new Tuple<List<MPPutInCouponInfo>, long>(dataList, count);
        }

        /// <summary>
        /// 后台分页查询发券详情集合
        /// </summary>
        /// <param name="entity">后台发券详情实体</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="SelecEnableNull">是否查询启用等于Null的数据</param>
        /// <returns></returns>
        public async Task<List<MPPutInCouponInfo>> GetByMPPutInCouponInfoList(MPPutInCouponInfo entity, int pageSize = 10, int pageIndex = 1, bool selecEnableNull = false)
        {
            //取得查询条件
            var filter = GetSelectWhere(entity, selecEnableNull);
            filter = filter & (Filter.Eq(nameof(MPPutInCouponInfo.Rank), 1) | Filter.Eq(nameof(MPPutInCouponInfo.Rank), 0));

            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            return await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip, readPreference: ReadPreference.Primary);

        }


        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="entity">后台发券详情表</param>
        /// <param name="SelecEnableNull">是否查询启用等于Null的数据</param>
        /// <returns></returns>
        private FilterDefinition<MPPutInCouponInfo> GetSelectWhere(MPPutInCouponInfo entity, bool SelecEnableNull = false)
        {
            var filter = Filter.And(Filter.Eq(nameof(MPPutInCouponInfo.MallID), entity.MallID));

            if (!string.IsNullOrEmpty(entity.CardNumber))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.CardNumber), entity.CardNumber));
            }

            if (entity.CardVoucherInfoID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherInfoID), entity.CardVoucherInfoID));
            }

            if (entity.IsEnable.HasValue || SelecEnableNull)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.IsEnable), entity.IsEnable));
            }

            if (entity.IsSend.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.IsSend), entity.IsSend));
            }

            if (entity.IsSuccess.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.IsSuccess), entity.IsSuccess));
            }

            if (entity.MPPutInCouponRuleID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), entity.MPPutInCouponRuleID));
            }

            if (!string.IsNullOrEmpty(entity.PhoneNumber))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.PhoneNumber), entity.PhoneNumber));
            }

            if (entity.UserID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponInfo.UserID), entity.UserID));
            }

            return filter;
        }

        #endregion

        #region 删除所有【后台发券模板ID】下的投放用户信息

        /// <summary>
        /// 删除所有【后台发券模板ID】下的投放用户信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <returns></returns>
        public async Task DeleteByMPPICRIDAll(long mallID, long mppicrID)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID);
            await this.DeleteManyAsync(filter);
        }

        #endregion

        #region 删除单个投放用户信息

        /// <summary>
        /// 删除单个投放用户信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="mppicrID">后台发券任务ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="cardNo">会员卡号</param>
        /// <returns></returns>
        public async Task Delete(long mallID, long mppicrID, long userID, string mobile, string cardNo)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID) & Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID)
                & Filter.Eq(nameof(MPPutInCouponInfo.UserID), userID) & Filter.Eq(nameof(MPPutInCouponInfo.PhoneNumber), mobile)
                & Filter.Eq(nameof(MPPutInCouponInfo.CardNumber), cardNo);
            await base.DeleteManyAsync(filter: filter);
        }

        /// <summary>
        /// 根据条件删除数据
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="phoneNumber">手机号码</param>
        /// <param name="cardNumber">会员卡号</param>
        /// <returns></returns>
        public async Task DelAddUser(long mppid, long mallID, long userID, string phoneNumber, string cardNumber)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppid) & Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInCouponInfo.UserID), userID) & Filter.Eq(nameof(MPPutInCouponInfo.PhoneNumber), phoneNumber) &
                   Filter.Eq(nameof(MPPutInCouponInfo.CardNumber), cardNumber);
            await base.DeleteManyAsync(filter: filter);
        }

        #endregion

        #region 处理验证失败的数据

        /// <summary>
        /// 处理验证失败的数据
        /// </summary>
        /// <param name="idList">后台发券详情ID集合</param>
        /// <returns></returns>
        public Task HandleFailData(List<string> idList)
        {
            var filter = Filter.In(nameof(MPPutInCouponInfo.ID), idList);
            var update = Update.Set(nameof(MPPutInCouponInfo.IsEnable), false)
                .Set(nameof(MPPutInCouponInfo.Desc), "用户不存在或已冻结");
            return this.UpdateManyAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion

        #region 处理重复的数据

        /// <summary>
        /// 处理重复的数据
        /// </summary>
        /// <param name="idList">后台发券详情ID集合</param>
        /// <returns></returns>
        public Task HandleRepeatData(List<string> idList)
        {
            var filter = Filter.In(nameof(MPPutInCouponInfo.ID), idList);
            var update = Update.Set(nameof(MPPutInCouponInfo.IsEnable), false)
                .Set(nameof(MPPutInCouponInfo.Desc), "重复用户");
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 检查重复的用户数据

        /// <summary>
        /// 检查重复的用户数据
        /// </summary>
        /// <param name="userIdList">用户ID集合</param>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<List<MPPutInCouponInfo>> CheckRepeatUserData(List<long> userIdList, long mppicrID, long mallID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID),
                Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID),
                Filter.In(nameof(MPPutInCouponInfo.UserID), userIdList),
                Filter.Eq(nameof(MPPutInCouponInfo.IsEnable), true));
            return this.GetListAsync(filter);
        }

        #endregion

        #region 检查重复的用户数据

        /// <summary>
        /// 检查重复的用户数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        public Task<MPPutInCouponInfo> CheckRepeatUserData(long userId, long mppicrID, long mallID)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID),
                 Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID),
                 Filter.Eq(nameof(MPPutInCouponInfo.UserID), userId),
                 Filter.Eq(nameof(MPPutInCouponInfo.IsEnable), true));
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 检查重复的用户数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        public Task<MPPutInCouponInfo> CheckRepeatUserData(long userId, long mppicrID, long mallID, long cvrid = 0)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponInfo.MallID), mallID),
                 Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), mppicrID),
                 Filter.Eq(nameof(MPPutInCouponInfo.UserID), userId),
                 Filter.Eq(nameof(MPPutInCouponInfo.IsEnable), true));
            filter = filter & (Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherRuleID), cvrid) | Filter.Eq(nameof(MPPutInCouponInfo.CardVoucherRuleID), 0));
            return this.GetAsync(filter);
        }

        #endregion

        /// <summary>
        /// 发券后的更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MPPutInCouponInfo> SendCouponToUpdate(MPPutInCouponInfo entity)
        {
            var mppici = await this.GetAsync(entity.ID);

            if (!string.IsNullOrEmpty(entity.Desc))
            {
                entity.Desc = entity.Desc + "；";
            }
            else
            {
                entity.Desc = string.Format("原始【UserID】：[{0}]；原始【PhoneNumber】：[{1}]；原始【CardNumber】：[{2}]；原始【CardVoucherInfoID】：[{3}]", mppici.UserID, mppici.PhoneNumber, mppici.CardNumber, entity.CardVoucherInfoID);
            }

            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponInfo.ID), entity.ID));
            var update = Update.Set(nameof(MPPutInCouponInfo.IsEnable), true)
                .Set(nameof(MPPutInCouponInfo.IsSend), entity.IsSend)
                .Set(nameof(MPPutInCouponInfo.IsSuccess), entity.IsSuccess)
                //.Set(nameof(MPPutInCouponInfo.PhoneNumber), entity.PhoneNumber)
                //.Set(nameof(MPPutInCouponInfo.UserID), entity.UserID)
                //.Set(nameof(MPPutInCouponInfo.CardNumber), entity.CardNumber)
                .Set(nameof(MPPutInCouponInfo.CardVoucherInfoID), entity.CardVoucherInfoID)
                .Set(nameof(MPPutInCouponInfo.NickName), entity.NickName)
                .Set(nameof(MPPutInCouponInfo.Desc), entity.Desc);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 发券后的更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MPPutInCouponInfo> SendCouponToUpdate_X(MPPutInCouponInfo entity)
        {
            var mppici = await this.GetAsync(x => x.MallID == entity.MallID & x.MPPutInCouponRuleID == entity.MPPutInCouponRuleID & x.Rank == entity.Rank
            & x.UserID == entity.UserID & x.PhoneNumber == entity.PhoneNumber & x.CardNumber == entity.CardNumber);

            if (!string.IsNullOrEmpty(entity.Desc))
            {
                entity.Desc = entity.Desc + "；";
            }
            entity.Desc += string.Format("原始【UserID】：[{0}]；原始【PhoneNumber】：[{1}]；原始【CardNumber】：[{2}]", mppici.UserID, mppici.PhoneNumber, mppici.CardNumber);

            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponInfo.MallID), entity.MallID),
                 Filter.Eq(nameof(MPPutInCouponInfo.MPPutInCouponRuleID), entity.MPPutInCouponRuleID),
                 Filter.Eq(nameof(MPPutInCouponInfo.Rank), entity.Rank),
                 Filter.Eq(nameof(MPPutInCouponInfo.UserID), entity.UserID),
                 Filter.Eq(nameof(MPPutInCouponInfo.PhoneNumber), entity.PhoneNumber),
                 Filter.Eq(nameof(MPPutInCouponInfo.CardNumber), entity.CardNumber)
                 );
            var update = Update.Set(nameof(MPPutInCouponInfo.IsEnable), true)
                .Set(nameof(MPPutInCouponInfo.IsSend), entity.IsSend)
                .Set(nameof(MPPutInCouponInfo.IsSuccess), entity.IsSuccess)
                .Set(nameof(MPPutInCouponInfo.PhoneNumber), entity.PhoneNumber)
                .Set(nameof(MPPutInCouponInfo.UserID), entity.UserID)
                //.Set(nameof(MPPutInCouponInfo.CardNumber), entity.CardNumber)
                .Set(nameof(MPPutInCouponInfo.CardVoucherInfoID), entity.CardVoucherInfoID)
                .Set(nameof(MPPutInCouponInfo.NickName), entity.NickName)
                .Set(nameof(MPPutInCouponInfo.Desc), entity.Desc);
            return await this.FindOneAndUpdateAsync(filter, update);
        }
    }
}
