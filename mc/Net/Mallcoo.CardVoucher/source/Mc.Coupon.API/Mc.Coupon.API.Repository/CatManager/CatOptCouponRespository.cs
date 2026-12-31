using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券冻结
    /// </summary>
    public class CatOptCouponRespository : Ext_CardVoucherBaseRepositoryAsync_Mongo<CatOptCoupon, long>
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
