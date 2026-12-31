using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 投放券管理-异步仓储
    /// </summary>
    public class PutInCouponManageRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInCouponManage, long>
    {
        #region 初始化

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 通过券投放ID集合查询券投放数据集合【发券接口专用】
        /// <summary>
        /// 通过投放券ID查询券投放数据
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public Task<List<PutInCouponManage>> GetListForSend(List<long> idList)
        {
            var filter = Filter.And(
                Filter.In(nameof(PutInCouponManage.ID), idList),
                Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
            return this.GetListAsync(filter);
        }
        #endregion

        #region 操作剩余库存

        /// <summary>
        /// 操作剩余库存【发券接口使用】
        /// </summary>
        /// <param name="picmID">投放券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="storeCount">库存【正数加，负数减】</param>
        /// <returns></returns>
        public Task<PutInCouponManage> OperatingStoreOverCount(long picmID, long mallID, long groupID, int storeCount)
        {
            var filter = Filter.Where(x => x.ID == picmID && x.State == State.Normal);
            //注：发券接口一定有商场ID，所以要先处理集团券数据
            if (groupID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID && x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.OneSelf));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }

            if (storeCount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(storeCount)));
            }
            var update = Update.Inc(nameof(PutInCouponManage.StoreOverGount), storeCount);//.Inc(nameof(PutInCouponManage.StoreCount), storeCount)
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 操作领取撤销数量
        /// <summary>
        /// 操作领取撤销库存
        /// </summary>
        /// <param name="picmID">投放券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="count">数量【正数加，负数减】</param>
        /// <returns></returns>
        public async Task OperatingCancelCount(long picmID, long mallID, int count)
        {
            var filter = Filter.Where(x => x.ID == picmID && x.MallID == mallID && x.State == State.Normal);
            if (count < 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CancelCount >= Math.Abs(count)));
            }
            var update = Update.Inc(nameof(PutInCouponManage.CancelCount), count);
            await UpdateOneAsync(filter: filter, update: update);
        }


        #endregion

        #region 修改券投放状态状态

        /// <summary>
        /// 修改券投放状态状态
        /// </summary>
        /// <param name="id">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> UpdatePutInCouponState(long id, long mallID, long userID, string userName, State currentState, State state)
        {
            var filter = Filter.And(Filter.Eq(nameof(PutInCouponManage.ID), id), Filter.Eq(nameof(PutInCouponManage.State), currentState));
            var update = Update.Set(nameof(PutInCouponManage.State), state);
            var data = await this.FindOneAndUpdateAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
            //新增日志
            await olra.Add(new OperatingLog()
            {
                ContentAfter = "把ID为【" + id + "】的数据状态改为" + state.Description(),
                MallID = mallID,
                OperatingID = userID,
                OperatingName = userName,
                OperatingTime = DateTime.Now,
                TableName = nameof(PutInCouponManage),
                Type = LogType.Delete
            });
            return data;
        }

        #endregion

        #region 修改卡券投放库存

        /// <summary>
        /// 修改卡券投放库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount">此处的库存数据是从修改投放状态的时候返回的</param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<PutInCouponManage> ModifyPutInConponStock(long id, int storeCount, long mallID, long userID, string userName, State currentState)
        {
            var filter = Filter.And(Filter.Eq(nameof(PutInCouponManage.ID), id), Filter.Eq(nameof(PutInCouponManage.State), currentState));
            var update = Update.Inc(nameof(PutInCouponManage.StoreCount), storeCount).Inc(nameof(PutInCouponManage.StoreOverGount), storeCount);
            var data = await this.FindOneAndUpdateAsync(filter, update);

            //新增日志
            await olra.Add(new OperatingLog()
            {
                ContentAfter = "对ID为【" + id + "】的数据【库存、剩余库存】进行操作，增加【" + storeCount + "】",
                MallID = mallID,
                OperatingID = userID,
                OperatingName = userName,
                OperatingTime = DateTime.Now,
                TableName = nameof(PutInCouponManage),
                Type = LogType.UpdateStoreCount
            });
            return data;
        }

        #endregion

        #region 修改卡券投放数据，包括库存

        /// <summary>
        /// 修改卡券投放数据，包括库存
        /// </summary>
        /// <param name="picmID">投放券ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="storeCount">库存</param>
        /// <param name="userID">操作人ID[后台用户]</param>
        /// <param name="userName">操作人名称[后台用户]</param>
        /// <param name="eachPersonMaxGet">每人至多领取多少</param>
        /// <param name="everyDayMaxGet">每日至多领取多少</param>
        /// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        /// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> ModifyPutInCoupon(PutInCouponEntity entity, long mallID, long userID, string userName)
        {
            PutInCouponManage picm = new PutInCouponManage();
            var date = DateTime.Now;
            string errorMessgae = string.Empty;
            PutInCouponManage contentAfter = new PutInCouponManage();
            try
            {
                var filter = Filter.And(
                     Filter.Eq(nameof(PutInCouponManage.ID), entity.ID),
                     Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
                     Filter.Eq(nameof(PutInCouponManage.State), State.Normal));

                contentAfter = await this.GetAsync(filter);

                if (entity.StoreCount < 0)
                {
                    filter = Filter.And(filter,
                        Filter.Gte(nameof(PutInCouponManage.StoreCount), Math.Abs(entity.StoreCount)),
                        Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(entity.StoreCount)));
                }
                var update = Update
                    .Inc(nameof(PutInCouponManage.StoreCount), entity.StoreCount)
                    .Inc(nameof(PutInCouponManage.StoreOverGount), entity.StoreCount)
                    .Set(nameof(PutInCouponManage.UpdateID), userID)
                    .Set(nameof(PutInCouponManage.UpdateName), userName)
                    .Set(nameof(PutInCouponManage.UpdateTime), date)
                    .Set(nameof(PutInCouponManage.EPMaxGet), entity.EPMaxGet)
                    .Set(nameof(PutInCouponManage.EDMaxGet), entity.EDMaxGet)
                    .Set(nameof(PutInCouponManage.EPEDMaxGet), entity.EPEDMaxGet)
                    .Set(nameof(PutInCouponManage.IsEPMaxGetInfinite), entity.IsEPMaxGetInfinite)
                    .Set(nameof(PutInCouponManage.IsEDMaxGetInfinite), entity.IsEDMaxGetInfinite)
                    .Set(nameof(PutInCouponManage.IsEPEDMaxGetInfinite), entity.IsEPEDMaxGetInfinite);

                picm = await this.FindOneAndUpdateAsync(filter, update);
            }
            catch (Exception ex)
            {
                errorMessgae = ex.Message;
                return null;
            }
            finally
            {
                //新增日志
                await olra.Add(new OperatingLog()
                {
                    ContentAfter = picm,
                    ContentBefore = contentAfter,
                    SysErrorMsg = errorMessgae,
                    MallID = mallID,
                    OperatingID = userID,
                    OperatingName = userName,
                    OperatingTime = date,
                    TableName = nameof(PutInCouponManage),
                    Type = LogType.UpdateStoreCount
                });
            }
            return picm;
        }

        #endregion


        #region 新增卡券投放

        /// <summary>
        /// 新增卡券投放
        /// </summary>
        /// <param name="picm">投放券管理实体</param>
        /// <returns></returns>
        public async Task<long> AddPutInCoupon(PutInCouponManage picm)
        {
            await this.InsertAsync(picm, writeConcern: WriteConcern.Acknowledged);
            //新增日志
            await olra.Add(new OperatingLog()
            {
                ContentAfter = picm,
                MallID = picm.MallID,
                OperatingID = picm.UpdateID,
                OperatingName = picm.UpdateName,
                OperatingTime = picm.UpdateTime,
                TableName = nameof(PutInCouponManage),
                Type = LogType.Add
            });
            return picm.ID;
        }

        #endregion

        #region 重置库存与重置库存回滚

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="id">投放券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> ResettingStock(PutInCouponEntity entity, long mallID, long userID, string userName)
        {
            //修改库存状态
            var picm = await UpdatePutInCouponState(entity.ID, mallID, userID, userName, State.Normal, State.Deleted);
            //判断是否修改成功
            if (picm == null)
            {
                return null;
            }

            //判断是否还需要重置
            if (picm.StoreOverGount < 1)
            {
                return picm;
            }
            int StoreOverGount = picm.StoreOverGount;
            //重置库存
            var data = await ModifyPutInConponStock(entity.ID, -picm.StoreOverGount, mallID, userID, userName, State.Deleted);
            data.StoreOverGount = StoreOverGount;
            return data;
        }

        /// <summary>
        /// 重置库存回滚
        /// </summary>
        /// <param name="id">投放券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task ResettingStockRollBack(PutInCouponEntity entity, long mallID, long userID, string userName)
        {
            //修改库存状态
            await UpdatePutInCouponState(entity.ID, mallID, userID, userName, State.Deleted, State.Normal);

            //重置库存回滚
            await ModifyPutInConponStock(entity.ID, entity.StoreCount, mallID, userID, userName, State.Normal);
        }

        #endregion

        #region 通过投放券模板ID集合获取券投放详情集合

        /// <summary>
        /// 通过投放券模板ID集合获取券投放详情集合
        /// </summary>
        /// <param name="idList">投放券模板ID集合</param>
        /// <returns></returns>
        public Task<List<PutInCouponManage>> GetList(List<long> idList)
        {
            return this.GetListAsync(p => idList.Contains(p.ID));
        }

        #endregion

        #region 通过商场ID和投放券模板ID集合获取券投放详情集合

        /// <summary>
        /// 通过商场ID和投放券模板ID集合获取券投放详情集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="idList">投放券模板ID集合</param>
        /// <returns></returns>
        public Task<List<PutInCouponManage>> GetList(long mallID, List<long> idList)
        {
            //由于全投放之后可以回收，回收之后的状态是delete，所以这个功能可能会影响已经领过券的用户显示券，暂时放开
            return this.GetListAsync(p => p.MallID == mallID & idList.Contains(p.ID)); //&p.State == State.Normal 
        }

        #endregion

        #region 根据ID集合获取其对应的投放信息集合
        /// <summary>
        /// 根据ID集合获取其对应的投放信息集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ids">投放ID集合</param>
        /// <returns></returns>
        public async Task<List<PutInCouponManage>> GetListByIDs(long mallID, IEnumerable<long> ids)
        {
            return await GetListAsync(x => x.MallID == mallID && ids.Contains(x.ID));
        }
        #endregion

    }
}
