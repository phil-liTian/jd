using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Repository
{

    [DependencyIoc(typeof(CatOptCouponRespository))]
    /// <summary>
    /// 券冻结
    /// </summary>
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

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CatOptCoupon> GetByID(long id)
        {
            return await base.GetAsync(x => x.ID == id);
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
            var update = Update.Set(nameof(CatOptCoupon.IsSend), true).Set(nameof(CatOptCoupon.Status), GrantStatus.Normal);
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

        #region 查询是否有需要解冻的数据
        /// <summary>
        /// 查询是否有需要解冻的数据
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetListCount()
        {
            var filter = Filter.Eq(nameof(CatOptCoupon.Status), GrantStatus.FrozenIn) & Filter.Eq(nameof(CatOptCoupon.IsSend), false) & Filter.Lt(nameof(CatOptCoupon.EffectiveEndTime), DateTime.Now);
            return await base.CountAsync(filter);
        }

        #endregion

        #region 数据导入

        ///// <summary>
        ///// 获取ID大于18647766的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatOptCoupon>> GetImportData()
        //{
        //    var filter = Filter.Gt(nameof(CatOptCoupon.ID), 18647766);
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}

        ///// <summary>
        ///// 获取OperatTime大于2019-10-24 06:53:06的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatOptCoupon>> GetImportDataForDate()
        //{
        //    var filter = Filter.Lt(nameof(CatOptCoupon.OperatTime), "2019-10-24 06:53:06");
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}

        #endregion
    }
}
