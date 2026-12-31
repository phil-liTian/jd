using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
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
    /// 投放券管理仓储
    /// </summary>
    public class PutInCouponManageRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInCouponManage, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(PutInCouponManage);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="picm">投放券管理实体</param>
        /// <returns></returns>
        public async Task<long> Add(PutInCouponManage picm)
        {
            await this.InsertAsync(picm, writeConcern: WriteConcern.Acknowledged);
            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = picm, MallID = picm.MallID, OperatingID = picm.UpdateID, OperatingName = picm.UpdateName, OperatingTime = picm.UpdateTime, TableName = TableName, Type = Enum.LogType.Add });
            return picm.ID;
        }

        #endregion

        #region 操作剩余库存

        /// <summary>
        /// 操作剩余库存
        /// </summary>
        /// <param name="picmID">投放券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="storeCount">库存【正数加，负数减】</param>
        /// <returns></returns>
        public Task<PutInCouponManage> OperatingStoreOverGount(long picmID, long mallID, int storeCount)
        {
            var filter = Filter.And(
                     Filter.Eq(nameof(PutInCouponManage.ID), picmID),
                     Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
                     Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
            if (storeCount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(storeCount)));
            }
            var update = Update.Inc(nameof(PutInCouponManage.StoreOverGount), storeCount);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 操作投放库存

        /// <summary>
        /// 操作投放库存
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
        public async Task<PutInCouponManage> OperatingStoreCount(long picmID, long mallID, int storeCount, long userID, string userName, int eachPersonMaxGet, int everyDayMaxGet, bool isEPMaxGetInfinite, bool isEDMaxGetInfinite)
        {
            PutInCouponManage picm = new PutInCouponManage();
            var date = DateTime.Now;
            string msg = "";
            PutInCouponManage contentAfter = new PutInCouponManage();
            try
            {
                var filter = Filter.And(
                     Filter.Eq(nameof(PutInCouponManage.ID), picmID),
                     Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
                     Filter.Eq(nameof(PutInCouponManage.State), State.Normal));

                contentAfter = await this.GetAsync(filter);

                if (storeCount < 0)
                {
                    filter = Filter.And(filter,
                        Filter.Gte(nameof(PutInCouponManage.StoreCount), Math.Abs(storeCount)),
                        Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(storeCount)));
                }
                var update = Update
                    .Inc(nameof(PutInCouponManage.StoreCount), storeCount)
                    .Inc(nameof(PutInCouponManage.StoreOverGount), storeCount)
                    .Set(nameof(PutInCouponManage.UpdateID), userID)
                    .Set(nameof(PutInCouponManage.UpdateName), userName)
                    .Set(nameof(PutInCouponManage.UpdateTime), date)
                    .Set(nameof(PutInCouponManage.EPMaxGet), eachPersonMaxGet)
                .Set(nameof(PutInCouponManage.EDMaxGet), everyDayMaxGet)
                .Set(nameof(PutInCouponManage.IsEPMaxGetInfinite), isEPMaxGetInfinite)
                .Set(nameof(PutInCouponManage.IsEDMaxGetInfinite), isEDMaxGetInfinite);

                picm = await this.FindOneAndUpdateAsync(filter, update);
            }
            catch (Exception)
            {
                msg = "更新失败";
                return null;
            }
            finally
            {
                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = picm, ContentBefore = contentAfter, MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = date, TableName = TableName, Type = Enum.LogType.UpdateStoreCount });
            }

            return picm;
        }

        #endregion

        #region 修改投放配置

        /// <summary>
        /// 修改投放配置
        /// </summary>
        /// <param name="picmID">投放券ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID[后台用户]</param>
        /// <param name="userName">操作人名称[后台用户]</param>
        /// <param name="eachPersonMaxGet">每人至多领取多少</param>
        /// <param name="everyDayMaxGet">每日至多领取多少</param>
        /// <param name="eachPersonEveryDayMaxGet">每人每日至多领取多少</param>
        /// <param name="isEPMaxGetInfinite">是否开启每人无限领取</param>
        /// <param name="isEDMaxGetInfinite">是否开启每日无限领取</param>
        /// <param name="isEPEDMaxGetInfinite">是否开启每人每日无限领取</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> UpdatePutInConfig(long picmID, long mallID, long userID, string userName, int eachPersonMaxGet, int everyDayMaxGet, int eachPersonEveryDayMaxGet, bool isEPMaxGetInfinite, bool isEDMaxGetInfinite, bool? isEPEDMaxGetInfinite)
        {
            PutInCouponManage picm = new PutInCouponManage();
            var date = DateTime.Now;
            string msg = "";
            PutInCouponManage contentAfter = new PutInCouponManage();
            try
            {
                var filter = Filter.And(
                     Filter.Eq(nameof(PutInCouponManage.ID), picmID),
                     Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
                     Filter.Eq(nameof(PutInCouponManage.State), State.Normal));

                contentAfter = await this.GetAsync(filter);

                var update = Update
                    .Set(nameof(PutInCouponManage.UpdateID), userID)
                    .Set(nameof(PutInCouponManage.UpdateName), userName)
                    .Set(nameof(PutInCouponManage.UpdateTime), date)
                    .Set(nameof(PutInCouponManage.EPMaxGet), eachPersonMaxGet)
                .Set(nameof(PutInCouponManage.EDMaxGet), everyDayMaxGet)
                .Set(nameof(PutInCouponManage.EPEDMaxGet), eachPersonEveryDayMaxGet)
                .Set(nameof(PutInCouponManage.IsEPMaxGetInfinite), isEPMaxGetInfinite)
                .Set(nameof(PutInCouponManage.IsEDMaxGetInfinite), isEDMaxGetInfinite)
                .Set(nameof(PutInCouponManage.IsEPEDMaxGetInfinite), isEPEDMaxGetInfinite);

                picm = await this.FindOneAndUpdateAsync(filter, update);
            }
            catch (Exception)
            {
                msg = "更新失败";
                return null;
            }
            finally
            {
                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = picm, ContentBefore = contentAfter, MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = date, TableName = TableName, Type = Enum.LogType.UpdateStoreCount });
            }

            return picm;
        }

        #endregion

        #region 通过投放券模板ID获取券投放详情

        /// <summary>
        /// 通过投放券模板ID获取券投放详情
        /// </summary>
        /// <param name="picmID">投放券模板ID</param>
        /// <returns></returns>
        public Task<PutInCouponManage> Get(long picmID)
        {
            return this.GetAsync(x => x.ID == picmID & x.State == State.Normal);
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

        //#region 通过商场ID和投放券模板ID集合获取券投放详情集合

        ///// <summary>
        ///// 通过商场ID和投放券模板ID集合获取券投放详情集合
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="idList">投放券模板ID集合</param>
        ///// <returns></returns>
        //public Task<List<PutInCouponManage>> GetList(long mallID, List<long> idList)
        //{
        //    //由于全投放之后可以回收，回收之后的状态是delete，所以这个功能可能会影响已经领过券的用户显示券，暂时放开
        //    return this.GetListAsync(p => p.MallID == mallID & idList.Contains(p.ID)); //&p.State == State.Normal 
        //}

        //#endregion

        //#region 通过商场ID和投放ID查询商场下所有投放数据

        ///// <summary>
        ///// 通过商场ID和投放ID查询商场下所有投放数据
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="picID">投放渠道ID</param>
        ///// <returns></returns>
        //public Task<List<PutInCouponManage>> GetList(long mallID, long picID)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
        //        Filter.Eq(nameof(PutInCouponManage.PutInChannelID), picID),
        //        Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
        //    return this.GetListAsync(filter);
        //}

        //#endregion

        #region 修改状态

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id">投放ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> UpdateState(long id, long mallID, long userID, string userName)
        {
            var filter = Filter.And(Filter.Eq(nameof(PutInCouponManage.ID), id), Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
            var update = Update.Set(nameof(PutInCouponManage.State), State.Deleted);
            var data = await this.FindOneAndUpdateAsync(filter, update);
            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = "把ID为【" + id + "】的数据状态改为逻辑删除", MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.UpdateState });
            return data;
        }

        #endregion

        #region 重置库存

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="id">投放ID</param>
        /// <param name="storeCount">库存</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">操作人ID</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> ResettingStock(long id, int storeCount, long mallID, long userID, string userName)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(PutInCouponManage.ID), id),
                 Filter.Eq(nameof(PutInCouponManage.State), State.Deleted));
            var update = Update
                .Inc(nameof(PutInCouponManage.StoreCount), storeCount)
                .Inc(nameof(PutInCouponManage.StoreOverGount), storeCount);

            var data = await this.FindOneAndUpdateAsync(filter, update);

            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = "对ID为【" + id + "】的数据库存进行减少操作，减少【" + storeCount + "】", MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.UpdateStoreCount });

            return data;
        }

        #endregion

        #region 获取投放ID

        /// <summary>
        /// 获取投放ID
        /// </summary>
        /// <param name="MallID">商场ID</param>
        /// <param name="Type">卡券类型</param>
        /// <param name="PICID">投放渠道ID</param>
        /// <param name="ThirdPartyID">第三方ID</param>
        /// <param name="ThirdPartyItemID">第三方ID子项ID(比如优惠的奖励计划ID)</param>
        /// <returns></returns>
        public Task<PutInCouponManage> GetPICMID(long MallID, CardVoucherType Type, long PICID, string ThirdPartyID, string ThirdPartyItemID)
        {
            var filter = Filter.And(Filter.Eq(nameof(PutInCouponManage.MallID), MallID),
                 Filter.Eq(nameof(PutInCouponManage.Type), Type),
                 Filter.Eq(nameof(PutInCouponManage.PutInChannelID), PICID),
                 Filter.Eq(nameof(PutInCouponManage.ThirdPartyID), ThirdPartyID),
                 Filter.Eq(nameof(PutInCouponManage.ThirdPartyItemID), ThirdPartyItemID));
            return this.GetAsync(filter);
        }

        #endregion

        //#region 修改团购撤销数量

        ///// <summary>
        ///// 修改团购撤销数量
        ///// </summary>
        ///// <param name="picmID">投放券模板ID</param>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="cancelCount">团购撤销数量</param>
        ///// <returns></returns>
        //public Task<PutInCouponManage> UpdateCancelCount(long picmID, long mallID)
        //{
        //    var filter = Filter.And(
        //             Filter.Eq(nameof(PutInCouponManage.ID), picmID),
        //             Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
        //             Filter.Eq(nameof(PutInCouponManage.State), State.Normal));

        //    var update = Update.Inc(nameof(PutInCouponManage.StoreOverGount), 1);
        //    return this.FindOneAndUpdateAsync(filter, update);
        //}

        //#endregion

        //#region 通过投放券模板ID集合获取券投放详情集合[接口]

        ///// <summary>
        ///// 通过投放券模板ID集合获取券投放详情集合
        ///// </summary>
        ///// <param name="idList">投放券模板ID集合</param>
        ///// <returns></returns>
        //public Task<List<PutInCouponManage>> GetPutInCouponManage(List<long> idList)
        //{
        //    return this.GetListAsync(p => idList.Contains(p.ID));
        //}

        //#endregion

        //#region 通过投放券模板ID集合获取券投放详情集合[接口]

        ///// <summary>
        ///// 通过投放券模板ID集合获取券投放详情集合
        ///// </summary>
        ///// <param name="idList">投放券模板ID集合</param>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public Task<List<PutInCouponManage>> GetPutInCouponManage(List<long> idList, long mallID)
        //{
        //    return this.GetListAsync(p => idList.Contains(p.ID) & p.MallID == mallID);
        //}

        //#endregion

        //#region 回收投放库存

        ///// <summary>
        ///// 回收某次投放的可用库存
        ///// </summary>
        ///// <param name="picmID"></param>
        ///// <param name="mallID"></param>
        ///// <param name="userID"></param>
        ///// <param name="userName"></param>
        ///// <returns>投放前的投放信息</returns>
        //public async Task<PutInCouponManage> RecyclingStoreCount(long picmID, long mallID, long userID, string userName)
        //{
        //    int recycleCount = 0;
        //    PutInCouponManage picm = new PutInCouponManage();
        //    var date = DateTime.Now;
        //    PutInCouponManage contentBefore = new PutInCouponManage();
        //    try
        //    {
        //        var filter = Filter.And(
        //             Filter.Eq(nameof(PutInCouponManage.ID), picmID),
        //             Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
        //             Filter.Eq(nameof(PutInCouponManage.State), State.Normal));

        //        contentBefore = await this.GetAsync(filter);
        //        recycleCount = -contentBefore.StoreOverGount;//减去当前的库存数据
        //        if (recycleCount < 0)
        //        {
        //            filter = Filter.And(filter, 
        //                Filter.Gte(nameof(PutInCouponManage.StoreCount), Math.Abs(recycleCount)),
        //                Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(recycleCount)));
        //        }
        //        var update = Update
        //            .Inc(nameof(PutInCouponManage.StoreCount), recycleCount)
        //            .Inc(nameof(PutInCouponManage.StoreOverGount), recycleCount)
        //            .Set(nameof(PutInCouponManage.UpdateID), userID)
        //            .Set(nameof(PutInCouponManage.UpdateName), userName)
        //            .Set(nameof(PutInCouponManage.UpdateTime), date);

        //        picm = await this.FindOneAndUpdateAsync(filter, update);
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //    finally
        //    {
        //        //新增日志
        //        await olra.Add(new OperatingLog()
        //        {
        //            ContentAfter = picm,
        //            ContentBefore = contentBefore,
        //            MallID = mallID,
        //            OperatingID = userID,
        //            OperatingName = userName,
        //            OperatingTime = date,
        //            TableName = TableName,
        //            Type = Enum.LogType.UpdateStoreCount
        //        });
        //    }

        //    return contentBefore;
        //}

        //#endregion

        #region 获取指定券模板的投放结果聚合
        /// <summary>
        /// 获取指定券模板的投放结果聚合
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrIDs">券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<AggregatePutInManageEntity>> GetPutInAggregate(long groupID, long mallID, IEnumerable<long> cvrIDs)
        {
            var filter = Filter.Where(x => cvrIDs.Contains(x.CouponCenterRuleID));
            if (mallID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID == groupID));
            }
            var groupForPICM = new MongoDB.Bson.BsonDocument() { { "_id", "$CouponCenterRuleID" }, { "Count", new MongoDB.Bson.BsonDocument("$sum", 1) } };
            return await AggregateAsync<AggregatePutInManageEntity, object>(filter, groupForPICM);
        }
        #endregion

        #region 获取指定券模板是否进行过投放
        /// <summary>
        /// 获取指定券模板是否进行过投放
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <returns>true：有投放，false：没投放</returns>
        public async Task<bool> IsPutIn(long groupID, long mallID, long cvrID)
        {
            var groupResult = await GetPutInAggregate(groupID, mallID, new List<long> { cvrID });
            if (groupResult.Count() > 0 && groupResult[0].Count > 0)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region 获取对应的所有投放列表
        /// <summary>
        /// 获取对应的所有投放列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<PutInCouponManage>> GetPage(PutInCouponManageParam param)
        {
            var filterPutInManage = GetSearchWhere(param);
            var projectionForPutInManage = Projection
                .Include(x => x.MallID).Include(x => x.MallName).Include(x => x.GroupID).Include(x => x.ShopID)
                .Include(nameof(PutInCouponManage.CardVoucherRuleID))
                .Include(nameof(PutInCouponManage.CouponCenterRuleID))
                .Include(nameof(PutInCouponManage.ThirdPartyID))
                .Include(nameof(PutInCouponManage.ThirdPartyName))
                .Include(nameof(PutInCouponManage.StoreCount))
                .Include(nameof(PutInCouponManage.StoreOverGount))
                .Include(nameof(PutInCouponManage.PutInChannelID))
                .Include(nameof(PutInCouponManage.PlatformType))
                .Include(nameof(PutInCouponManage.LevelType))
                .Include(nameof(PutInCouponManage.PutInLevelType))
                .Include(nameof(PutInCouponManage.MallName))
                .Include(nameof(PutInCouponManage.CreateName))
                .Include(nameof(PutInCouponManage.UpdateName))
                .Include(nameof(PutInCouponManage.UpdateTime))
                .Include(x => x.LevelType).Include(x => x.PutInLevelType);

            var sort = Sort.Descending(x => x.ID);
            int skipCount = ((param.PageIndex - 1) * param.PageSize);
            return await GetListAsync(filterPutInManage, projectionForPutInManage, sort: sort, limit: param.PageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取对应的所有投放列表总数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(PutInCouponManageParam param)
        {
            var filterPutInManage = GetSearchWhere(param);
            return await CountAsync(filterPutInManage);
        }


        /// <summary>
        /// 获取对应的所有投放列表 查询条件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public FilterDefinition<PutInCouponManage> GetSearchWhere(PutInCouponManageParam param)
        {
            FilterDefinition<PutInCouponManage> filter = null;

            #region 集团层和商场层处理
            if (param.MPLevelType == MPLevelType.Mall)  //商场层
            {
                filter = Filter.Eq(nameof(PutInCouponManage.MallID), param.MallID);
                //商场层不包含 商户自建券模板的投放数据
                filter &= Filter.Where(x => !(x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.OneSelf));
            }
            else if (param.MPLevelType == MPLevelType.Group)  //集团层
            {
                filter = Filter.Eq(nameof(PutInCouponManage.GroupID), param.GroupID);
                //1. 集团券
                filter &= Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.LevelType), LevelType.Group));
            }
            else   //商户层
            {
                filter = Filter.Eq(nameof(PutInCouponManage.MallID), param.MallID);
                filter &= Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.ShopID), param.ShopID));
                filter &= Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.LevelType), LevelType.Shop));
            }
            #endregion

            #region 券模板相关ID查询

            #region 券渠道自己的模板ID查询
            if (param.RuleID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(CardVoucherRule.CVRID, param.RuleID));
            }

            if (param.PlatformType > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.PlatformType), param.PlatformType));
            }
            #endregion

            #region 券中心的模板ID查询
            if (param.CCRuleID > 0 || param.CCRuleID == -1)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.CouponCenterRuleID), param.CCRuleID));
            }
            #endregion

            #region 集团券的模板ID查询
            if (param.GroupRuleID > 0 || param.GroupRuleID == -1)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.GroupRuleID), param.GroupRuleID));
            }
            #endregion

            #endregion

            if (param.PutInChannelID != 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.PutInChannelID), param.PutInChannelID));
            }

            if (!string.IsNullOrEmpty(param.ThirdPartyName))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.ThirdPartyName), param.ThirdPartyName));
            }

            //券投放主体类型
            if (param.PutInLevelType > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.PutInLevelType), param.PutInLevelType));
            }

            #region 券所属方类别查询
            switch (param.BlevelType)
            {
                case BlevelType.Group:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case BlevelType.Mall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Mall && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case BlevelType.GroupToMall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Group && x.CreateLevelType == CreateLevelType.Distribution));
                    break;
                case BlevelType.Shop:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.OneSelf));
                    break;
                case BlevelType.ShopToMall:
                    filter = Filter.And(filter, Filter.Where(x => x.LevelType == LevelType.Shop && x.CreateLevelType == CreateLevelType.Distribution));
                    break;
            }
            #endregion

            #region 券投放商场
            if (param.PICMMallIDList != null && param.PICMMallIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => param.PICMMallIDList.Contains(x.MallID)));
            }
            #endregion

            #region 券渠道
            if (param.PlatformType > 0)
            {
                filter &= Filter.Where(x => x.PlatformType == param.PlatformType);
            }
            #endregion

            //券类别
            if (param.Type > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(PutInCouponManage.Type), param.Type));
            }

            return filter;
        }
        #endregion
    }
}
