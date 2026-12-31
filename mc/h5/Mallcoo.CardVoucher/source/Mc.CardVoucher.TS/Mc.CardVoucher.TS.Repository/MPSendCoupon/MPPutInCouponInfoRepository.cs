using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository
{
    /// <summary>
    /// 后台发券详情表-异步仓储
    /// </summary>

    public class MPPutInCouponInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<MPPutInCouponInfo, string>
    {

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
    }
}
