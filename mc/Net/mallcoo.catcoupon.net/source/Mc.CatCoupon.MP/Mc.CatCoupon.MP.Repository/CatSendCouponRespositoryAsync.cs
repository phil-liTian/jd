using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Repository
{
    /// <summary>
    /// 猫管家2.0主动发券规则
    /// </summary>
    [DependencyIoc(typeof(CatSendCouponRespositoryAsync))]
    public class CatSendCouponRespositoryAsync : CatCouponBaseRepositoryAsync_Mongo<CatSendCoupon, long>
    {
        #region 集合新增
        /// <summary>
        /// 发券主表信息新增
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task InsertList_Async(List<CatSendCoupon> list)
        {
            await base.InsertBatchAsync(entities: list);
        }
        #endregion

        #region 新增
        /// <summary>
        /// 发券主表信息新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(CatSendCoupon entity)
        {
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0) return true; else return false;
        }
        #endregion

        #region 通过ID删除
        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> Del_Async(long id)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var findModel = await base.FindOneAndDeleteAsync(filter: filter);
            if (findModel != null) return true; else return false;
        }

        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DelList_Async(List<long> idList)
        {
            var filter = Filter.In(nameof(CatSendCoupon.ID), idList);
            await base.DeleteManyAsync(filter: filter);
            return true;
        }
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CatSendCoupon> GetByID(long id)
        {
            return await base.GetAsync(x => x.ID == id);
        }

        #endregion 

        #region 通过ID修改投放ID
        /// <summary>
        /// 通过ID修改投放ID
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="putID">投放ID</param>
        /// <returns></returns>
        public async Task<bool> UpdatePutID(long id, long putID)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var update = Update.Set(nameof(CatSendCoupon.PICMID), putID);
            var findModel = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findModel != null) return true; else return false;
        }
        #endregion 

        #region 修改每人最多领取
        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="maxGet"></param>
        /// <returns></returns>
        public async Task<bool> UpdateEPMaxGet(long id, long maxGet)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var update = Update.Set(nameof(CatSendCoupon.EPMaxGet), maxGet);
            var findModel = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findModel != null) return true; else return false;
        }

        #endregion

        #region 修改每人每天最多领取
        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        /// <param name="id"></param>
        /// <param name="maxGet"></param>
        /// <returns></returns>
        public async Task<bool> UpdateEPedMaxGet(long id, long maxGet)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var update = Update.Set(nameof(CatSendCoupon.EPEDMaxGet), maxGet);
            var findModel = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findModel != null) return true; else return false;
        }

        #endregion

        #region 修改每日最多发放
        /// <summary>
        /// 修改每日最多发放
        /// </summary>
        /// <param name="id"></param>
        /// <param name="maxSend"></param>
        /// <returns></returns>
        public async Task<bool> UpdateEdMaxSend(long id, int? maxSend)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var update = Update.Set(nameof(CatSendCoupon.EDMaxSend), maxSend);
            var findModel = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findModel != null;
        }

        #endregion

        #region 根据券ID与商家查询
        /// <summary>
        /// 根据券ID与商家查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="cvrid">卡券规则ID</param>
        /// <param name="shopIdList">商家ID集合</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByCVIId(long mallId, long cvrid, List<long> shopIdList)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mallId) & Filter.Eq(nameof(CatSendCoupon.CardVoucherRuleID), cvrid) & Filter.Where(x => shopIdList.Contains(x.JoinShop.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleNO).Include(x => x.CardVoucherRuleName).Include(x => x.JoinShop);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询
        /// <summary>
        /// 通过条件查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId">shopid为0就表示查询商场券</param>
        /// <param name="ruleNo"></param>
        /// <param name="ruleName"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CatSendCoupon>, long>> GetList_Async(long mallId, long shopId, string ruleNo, string ruleName, string name, VerificationType? type, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mallId) & Filter.Eq(nameof(CatSendCoupon.ShopId), shopId);
            if (!string.IsNullOrEmpty(ruleNo))
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.CardVoucherRuleNO), ruleNo);
            }
            if (!string.IsNullOrEmpty(ruleName))
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.CardVoucherRuleName), ruleName);
            }
            if (!string.IsNullOrEmpty(name))
            {
                var shopFilter = Filter.Eq(nameof(CatSendCoupon.JoinShop) + "." + nameof(JoinShop.Name), name);
                var mallFilter = Filter.ElemMatch(nameof(CatSendCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).Eq("UName", name));
                filter = filter & Filter.Or(shopFilter, mallFilter);
            }
            if (type.HasValue && (int)type.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.Verification), type.Value);
            }

            var count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(CatSendCoupon.ID)), limit: pageSize, skip: _skip);
            return new Tuple<List<CatSendCoupon>, long>(item1: list, item2: count);
        }

        #endregion

        #region 选择券列表
        /// <summary>
        /// 选择券列表
        /// </summary>
        /// <param name="param">SelCouponListParam</param>
        /// <returns>Response<List<RefCouponListModel>></returns>
        public async Task<Tuple<List<CatSendCoupon>, long>> GetPageList(SelCouponListParam param)
        {
            ///取得查询条件
            var filter = Filter.And(Filter.Eq(nameof(CatSendCoupon.MallID), param.MallID));
            if (param.ShopID > 0)
            {
                //filter = Filter.And(filter, Filter.ElemMatch(nameof(CatSendCoupon.JoinShop), (new FilterDefinitionBuilder<Entity.JoinShop>()).Eq("ID", param.ShopID)));
                filter = Filter.And(filter, Filter.Eq(nameof(CatSendCoupon.JoinShop) + ".ID", param.ShopID));
            }
            else
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(CatSendCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).Eq("ID", param.UserID)));
            }

            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);

            var dataList = await this.GetListAsync(filter: filter, sort: Sort.Descending(p => p.ID));

            return new Tuple<List<CatSendCoupon>, long>(dataList, count);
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
        public async Task<bool> IsExists(long? id, long mid, long cvid, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mid) & Filter.Eq(nameof(CatSendCoupon.CardVoucherRuleID), cvid) & Filter.Eq(nameof(CatSendCoupon.Verification), type);
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ID != id.Value);
            }
            if (type == VerificationType.ShopVerification && joinShopList != null && joinShopList.Count > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(CatSendCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList());
            }
            else if (type == VerificationType.MallVerification && joinMallUserList != null && joinMallUserList.Count > 0)
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(CatSendCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).In("ID", joinMallUserList.Select(o => o.ID).ToList())));
            }
            if (attributeType.HasValue)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.AttributeType), attributeType.Value);
            }
            return (await base.GetAsync(filter: filter) != null);
        }

        public async Task<bool> IsExists(long? id, long mid, List<long> cvrdList, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mid) & Filter.Eq(nameof(CatSendCoupon.Verification), type);

            if (cvrdList.Count > 0)
            {
                filter = filter & Filter.In(nameof(CatSendCoupon.CardVoucherRuleID), cvrdList);
            }
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ID != id.Value);
            }
            if (type == VerificationType.ShopVerification && joinShopList != null && joinShopList.Count > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(CatSendCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList());
            }
            else if (type == VerificationType.MallVerification && joinMallUserList != null && joinMallUserList.Count > 0)
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(CatSendCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).In("ID", joinMallUserList.Select(o => o.ID).ToList())));
            }
            if (attributeType.HasValue)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.AttributeType), attributeType.Value);
            }
            return (await base.GetAsync(filter: filter) != null);
        }

        #endregion

        #region 查询已经使用的券
        public async Task<List<CatSendCoupon>> IsExistsList(long? id, long mid, List<long> cvrdList, VerificationType type, List<Entity.JoinShop> joinShopList, List<JoinMallUser> joinMallUserList, AttributeType? attributeType)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mid) & Filter.Eq(nameof(CatSendCoupon.Verification), type);

            if (cvrdList.Count > 0)
            {
                filter = filter & Filter.In(nameof(CatSendCoupon.CardVoucherRuleID), cvrdList);
            }
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Where(x => x.ID != id.Value);
            }
            if (type == VerificationType.ShopVerification && joinShopList != null && joinShopList.Count > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(CatSendCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList());
            }
            else if (type == VerificationType.MallVerification && joinMallUserList != null && joinMallUserList.Count > 0)
            {
                filter = Filter.And(filter, Filter.ElemMatch(nameof(CatSendCoupon.JoinMallUserIDList), (new FilterDefinitionBuilder<JoinMallUser>()).In("ID", joinMallUserList.Select(o => o.ID).ToList())));
            }
            if (attributeType.HasValue)
            {
                filter = filter & Filter.Eq(nameof(CatSendCoupon.AttributeType), attributeType.Value);
            }
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 修改商场用户信息
        /// <summary>
        /// 修改商场用户信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="list">商场用户列表</param>
        /// <param name="uid">用户ID</param>
        /// <param name="operatorN">操作人名称</param>
        public async Task<bool> UpdateMallUsrList(long id, List<JoinMallUser> list, long uid, string operatorN)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
            var update = Update.Set(nameof(CatSendCoupon.JoinMallUserIDList), list).Set(nameof(CatSendCoupon.OperatorID), uid).Set(nameof(CatSendCoupon.OperatorName), operatorN);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null) return true; else return false;
        }
        #endregion


        #region 通过商户ID查询已经生成好的卡券
        /// <summary>
        /// 通过商户与商场ID查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="joinShopList">商户</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByShopIDList(long mallId, long cvrID, List<Entity.JoinShop> joinShopList, AttributeType attributeType)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mallId) & Filter.Eq(nameof(CatSendCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(CatSendCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList()) & Filter.Eq(nameof(CatSendCoupon.CardVoucherRuleID), cvrID) & Filter.Eq(nameof(CatSendCoupon.AttributeType), attributeType);
            var projection = Projection.Include(nameof(CatSendCoupon.CardVoucherRuleNO)).Include(nameof(CatSendCoupon.CardVoucherRuleName)).Include(nameof(CatSendCoupon.JoinShop));
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 通过商户ID查询已经生成好的卡券
        /// <summary>
        /// 通过商户ID查询已经生成好的卡券
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="cvrIDList">卡券规则ID</param>
        /// <param name="joinShopList">商家</param>
        /// <param name="attributeType">属性</param>
        /// <returns></returns>
        public async Task<List<CatSendCoupon>> GetListByCVRIDListShopIDList(long mallId, List<long> cvrIDList, List<Entity.JoinShop> joinShopList, AttributeType attributeType)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.MallID), mallId) & Filter.Eq(nameof(CatSendCoupon.Verification), VerificationType.ShopVerification) & Filter.In(nameof(CatSendCoupon.JoinShop) + ".ID", joinShopList.Select(o => o.ID).ToList()) & Filter.In(nameof(CatSendCoupon.CardVoucherRuleID), cvrIDList) & Filter.Eq(nameof(CatSendCoupon.AttributeType), attributeType);
            var projection = Projection.Include(nameof(CatSendCoupon.CardVoucherRuleNO)).Include(nameof(CatSendCoupon.CardVoucherRuleName)).Include(nameof(CatSendCoupon.JoinShop));
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 数据导入

        ///// <summary>
        ///// 获取ID大于等于21492的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatSendCoupon>> GetImportData()
        //{
        //    var filter = Filter.Gte(nameof(CatSendCoupon.ID), 21492);
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}

        #endregion


        #region 刷数据

        public async Task UpdateCatSendCoupon(CatSendCoupon catSendCoupon)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), catSendCoupon.ID);
            var update = Update.Set(nameof(catSendCoupon.ShopId), catSendCoupon.ShopId);
            await this.UpdateOneAsync(l => l.ID == catSendCoupon.ID, update);
        }



        #endregion

        public async Task UpdateReceiveLimit(CatSendCoupon entity)
        {
            var filter = Filter.Eq(nameof(CatSendCoupon.ID), entity.ID);
            var update = Update.Set(nameof(CatSendCoupon.IsOpenCouponReceiveLimit), entity.IsOpenCouponReceiveLimit)
                .Set(nameof(CatSendCoupon.CouponReceiveLimit),entity.CouponReceiveLimit)
                .Set(nameof(CatSendCoupon.LastUpdateTime), DateTime.Now)
                .Set(nameof(CatSendCoupon.OperatorID),entity.OperatorID)
                .Set(nameof(CatSendCoupon.OperatorName),entity.OperatorName);
            await this.UpdateOneAsync(l => l.ID == entity.ID, update);
        }

        //#region 修改商户信息
        ///// <summary>
        ///// 修改商户信息
        ///// </summary>
        ///// <param name="id">ID</param>
        ///// <param name="shop">商户</param>
        ///// <param name="uid">用户ID</param>
        ///// <param name="operatorN">操作人名称</param>
        //public async Task<bool> UpdateShop(long id, Entity.JoinShop shop, long uid, string operatorN)
        //{
        //    var filter = Filter.Eq(nameof(CatSendCoupon.ID), id);
        //    var update = Update.Set(nameof(CatSendCoupon.JoinShop), shop)
        //        .Set(nameof(CatSendCoupon.LastUpdateTime), DateTime.Now)
        //        .Set(nameof(CatSendCoupon.OperatorID), uid)
        //        .Set(nameof(CatSendCoupon.OperatorName), operatorN);
        //    var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
        //    if (findEn != null) return true; else return false;
        //}
        //#endregion

    }
}
