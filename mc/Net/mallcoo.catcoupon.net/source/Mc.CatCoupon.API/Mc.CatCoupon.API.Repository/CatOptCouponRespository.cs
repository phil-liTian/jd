using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// 券冻结
    /// </summary>
    [DependencyIoc(typeof(CatOptCouponRespository))]
    public class CatOptCouponRespository : CatCouponBaseRepositoryAsync_Mongo<CatOptCoupon, long>
    {

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(CatOptCoupon entity)
        {
            await base.InsertAsync(entity);
        }

        #endregion

        /// <summary>
        /// 设置 全部领取状态为成功或者失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isAllSuccess">是否全部成功（true：全部成功，false：全部失败）</param>
        /// <returns></returns>
        public async Task SetAllSuccess(long id, bool isAllSuccess)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsAllSuccess, isAllSuccess);

            await UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetByID(long id, long mallId)
        {
            return await base.GetAsync(x => x.ID == id && x.MallID == mallId);
        }

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetByGuid(string guid, long mallId)
        {
            long id = 0;
            CatOptCoupon catcoupon = null;
            if (long.TryParse(guid, out id))
            {
                catcoupon = await base.GetAsync(x => x.ID == id && x.MallID == mallId);
                if (catcoupon == null || !string.IsNullOrEmpty(catcoupon.Guid))
                {
                    return null;
                }
                return catcoupon;
            }
            else
            {
                return await base.GetAsync(x => x.Guid == guid && x.MallID == mallId);
            }
        }

        #endregion

        #region 通过二维码唯一ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetByQrID(string qrid)
        {
            return await base.GetAsync(x => x.QrID == qrid);
        }

        #endregion

        #region 修改状态
        /// <summary>
        /// 把什么状态修改为什么状态
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="id">ID</param>
        /// <param name="beforeStatus">修改前状态.</param>
        /// <param name="afterStatus">修改后状态</param>
        /// <returns></returns>
        public async Task<CatOptCoupon> ModifyStatus(long mallId, long id, GrantStatus beforeStatus, GrantStatus afterStatus)
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.ID), id) & Filter.Eq(nameof(CatOptCoupon.MallID), mallId) & Filter.Eq(nameof(CatOptCoupon.Status), beforeStatus);
            var update = Update.Set(nameof(CatOptCoupon.Status), afterStatus);//.Set(nameof(CatOptCoupon.IsSend), true) ;
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改状态

        /// <summary>
        /// 把冻结中状态更改为已解冻，并且发放状态更改为已发放
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CatOptCoupon> FindAndModifySendStatus(long mallId, long id)
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.ID), id) & Filter.Eq(nameof(CatOptCoupon.MallID), mallId) & Filter.Eq(nameof(CatOptCoupon.Status), GrantStatus.FrozenIn);
            var update = Update.Set(nameof(CatOptCoupon.IsSend), true)
                .Set(nameof(CatOptCoupon.Status), GrantStatus.Normal);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 把数据改为已发放

        public async Task ModifySendStatus(long mallId, long id)
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.ID), id) & Filter.Eq(nameof(CatOptCoupon.MallID), mallId);
            var update = Update.Set(nameof(CatOptCoupon.IsSend), true).Set(nameof(CatOptCoupon.Status), GrantStatus.Normal);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新为已经指定用户发券了
        /// add by jiangzhiwei 2018年5月15日21:20:32 不支持同一个冻结做两次指定用户发券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task ModifySendWithUser(long mallId, long id)
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.ID), id) & Filter.Eq(nameof(CatOptCoupon.MallID), mallId);
            var update = Update.Set(nameof(CatOptCoupon.SendWithUser), true);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion 

        #region 服务定时修改状态
        /// <summary>
        /// 服务定时修改状态
        /// </summary>
        /// <returns></returns>
        public async Task<UpdateResult> ModifyStatusTiming()
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.Status), GrantStatus.FrozenIn) & Filter.Gt(nameof(CatOptCoupon.EffectiveEndTime), DateTime.Now);
            var update = Update.Set(nameof(CatOptCoupon.Status), GrantStatus.Normal);
            return await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 查找需要回滚库存的数据
        /// <summary>
        /// 获取需要回滚库存的数据
        /// </summary>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetResetData()
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.Status), GrantStatus.FrozenIn) & Filter.Eq(nameof(CatOptCoupon.IsSend), false) & Filter.Lt(nameof(CatOptCoupon.EffectiveEndTime), DateTime.Now);
            var update = Update.Set(nameof(CatOptCoupon.Status), GrantStatus.Thawing);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

    }
}
