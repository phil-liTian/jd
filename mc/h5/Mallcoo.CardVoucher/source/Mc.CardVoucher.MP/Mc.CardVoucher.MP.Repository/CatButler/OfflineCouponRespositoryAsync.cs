using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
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
    /// 线下主动发券
    /// </summary>
    public class OfflineCouponRespositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<OfflineCoupon, long>
    {
        #region 查询数据

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="entity">发券实体</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="skip">跳过多少条记录</param>
        /// <param name="limit">查询多少条记录</param>
        /// <returns></returns>
        public async Task<Tuple<List<OfflineCoupon>, long>> GetList(OfflineCoupon entity, string shopName, int skip = 0, int limit = 10)
        { 
            //取得查询条件
            var filter = GetSelectWhere(entity: entity, shopName: shopName);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);

            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(OfflineCoupon.LastUpdateTime)), limit: limit, skip: skip);
            return new Tuple<List<OfflineCoupon>, long>(list, count);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<OfflineCoupon>> GetListByMSID(long? shopid, long? mallid, long? uid)
        {
            var filter = Filter.Empty;
            var projetion = Projection.Include(x => x.ID).Include(x => x.PICMID).Include(x => x.Type).Include(x => x.CardVoucherRuleID).Include(x => x.CardVoucherRuleName);
            if (shopid.HasValue && shopid.Value > 0)
            {
                filter = Filter.Eq(nameof(OfflineCoupon.Verification), VerificationType.ShopVerification) & Filter.Eq(nameof(OfflineCoupon.JoinShop) + ".ID", shopid.Value);
            }
            else if (mallid.HasValue && mallid.Value > 0 && uid.HasValue && uid.Value > 0)
            {
                filter = Filter.Eq(nameof(OfflineCoupon.Verification), VerificationType.MallVerification) & Filter.Eq(nameof(OfflineCoupon.MallID), mallid.Value) & Filter.ElemMatch(nameof(OfflineCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).Eq("ID", uid.Value));
            }
            else
            {
                return new List<OfflineCoupon>();
            }
            return await base.GetListAsync(filter: filter, projection: projetion, sort: Sort.Descending(x => x.ID), limit: 999);
        }

        #endregion

        #region 获取查询条件返回影响行数
        /// <summary>
        /// 获取查询条件 返回总的记录数
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="shopName">商户名称</param>
        /// <returns></returns>
        private FilterDefinition<OfflineCoupon> GetSelectWhere(OfflineCoupon entity, string shopName)
        {
            var filter = Filter.Eq(nameof(OfflineCoupon.MallID), entity.MallID);
            //券编号
            if (!string.IsNullOrEmpty(entity.CardVoucherRuleNO))
            {
                filter = Filter.Eq(nameof(OfflineCoupon.CardVoucherRuleNO), entity.CardVoucherRuleNO);
            }
            //券名称
            if (!string.IsNullOrEmpty(entity.CardVoucherRuleName))
            {
                filter = filter & Filter.Eq(nameof(OfflineCoupon.CardVoucherRuleName), entity.CardVoucherRuleName);
            }
            if ((int)entity.Verification > 1)
            {
                filter = filter & Filter.Eq(nameof(OfflineCoupon.Verification), entity.Verification);
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = filter & Filter.Eq(nameof(OfflineCoupon.JoinShop) + "."+nameof(Mc.CardVoucher.Entity.JoinShop.Name), shopName);
                //filter = filter & Filter.Where(x => x.JoinShop.Name.Contains(shopName));
            }
            return filter;
        }
        #endregion

        #region 查询当前券当前商场或商户已经插入数据

        /// <summary>
        /// 判断商场或商家数据是否已经插入过
        /// </summary>
        /// <param name="cvid">券编号</param>
        /// <param name="type">发券方(2商场；3商家)</param>
        /// <param name="joinShopList">商家集合</param>
        /// <param name="joinMallUserIDList">商场集合</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id, long mid, long cvid, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList)
        {
            var filter = Filter.Eq(nameof(OfflineCoupon.MallID), mid) & Filter.Eq(nameof(OfflineCoupon.CardVoucherRuleID), cvid) & Filter.Eq(nameof(OfflineCoupon.Verification), type);
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ID != id.Value);
            }
            if (type == VerificationType.ShopVerification && joinShopList != null && joinShopList.Count > 0)
            {
                //filter = filter & Filter.ElemMatch(nameof(OfflineCoupon.JoinShop), (new FilterDefinitionBuilder<Entity.JoinShop>()).In("ID", joinShopList.Select(o => o.ID).ToList()));
                filter = filter & Filter.Eq(nameof(OfflineCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(OfflineCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList());
            }
            else if (type == VerificationType.MallVerification && joinMallUserList != null && joinMallUserList.Count > 0)
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(OfflineCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).In("ID", joinMallUserList.Select(o => o.ID).ToList())));
            }
            return (await base.GetAsync(filter: filter) != null);
        }

        #endregion 

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(OfflineCoupon entity)
        {
            //var filter = Filter.Eq(nameof(OfflineCoupon.CardVoucherRuleID), entity.CardVoucherRuleID) & Filter.Eq(nameof(OfflineCoupon.Verification), entity.Verification);
            //if(entity.Verification== VerificationType.ShopVerification)
            //{
            //    filter = filter  & Filter.Where(x => x.JoinShop != null && x.JoinShop.ID == entity.JoinShop.ID);
            //}
            //else if (entity.Verification == VerificationType.MallVerification && entity.JoinMallUserIDList!=null)
            //{
            //    //filter = Filter.And(filter, Filter.ElemMatch(nameof(CardVoucherRule.JoinShopList), (new FilterDefinitionBuilder<JoinShop>()).In("ID", shopIDList)));
            //    filter = Filter.And(filter, Filter.ElemMatch(nameof(OfflineCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).In("ID", entity.JoinMallUserIDList.Select(o => o.ID).ToList())));
            //}


            //FindOneAndUpdateAsync()
            await base.InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
                return false;
        }

        /// <summary>
        /// 新增多条记录
        /// </summary>
        /// <param name="offCouponList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddBatch(List<OfflineCoupon> offCouponList)
        {
            await base.InsertBatchAsync(offCouponList);
        }

        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="putid">投放ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdatePutID(long id, long putid)
        {
            var filter = Filter.Eq(nameof(OfflineCoupon.ID), id);
            var update = Update.Set(x => x.PICMID, putid);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 通过ID修改商场用户列表
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="list">商场用户列表</param>
        /// <param name="uid">修改人ID</param>
        /// <param name="operatorN">操作人</param>
        /// <returns></returns>
        public async Task<bool> UpdateMallUsrList(long id, List<JoinMallUser> list, long uid, string operatorN)
        {
            var filter = Filter.Eq(nameof(OfflineCoupon.ID), id);
            var update = Update.Set(nameof(OfflineCoupon.JoinMallUserIDList), list).Set(nameof(OfflineCoupon.OperatorID), uid).Set(nameof(OfflineCoupon.OperatorName), operatorN).Set(nameof(OfflineCoupon.LastUpdateTime), DateTime.Now);
            var selEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return selEntity != null;
        }

        #endregion

        #region 修改投放量

        ///// <summary>
        ///// 修改投放量
        ///// </summary>
        ///// <param name="id">发券ID</param>
        ///// <param name="operatorCount">修改的投放数量(正数为加；负数为减)</param>
        ///// <param name="operatorID"></param>
        ///// <param name="operatorName"></param>
        ///// <returns></returns>
        //public async Task<bool> UpdateStoreCount(long id,int operatorCount, long operatorID, string operatorName)
        //{
        //    var filter = Filter.Eq(nameof(OfflineCoupon.ID), id) & Filter.Gte(nameof(OfflineCoupon.StoreCount), operatorCount);
        //    var update = Update.Inc(nameof(OfflineCoupon.StoreCount), operatorCount).Set(nameof(OfflineCoupon.OperatorID), operatorID).Set(nameof(OfflineCoupon.OperatorName), operatorName).Set(nameof(OfflineCoupon.LastUpdateTime), DateTime.Now);

        //    var findModel = await base.FindOneAndUpdateAsync(filter: filter, update: update);
        //    return findModel != null;
        //}


        #endregion

        #region 通过投放ID查询线下发券数据

        /// <summary>
        /// 通过投放ID查询线下发券数据
        /// </summary>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public Task<OfflineCoupon> GetByPICMID(long picmID)
        {
            return this.GetAsync(x => x.PICMID == picmID);
        }

        #endregion
    }
}
