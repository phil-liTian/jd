using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 后台发券模板表-异步仓储
    /// </summary>
    public class MPPutInCouponRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<MPPutInCouponRule, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(MPPutInCouponRule);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
            }
        }

        /// <summary>
        /// 投放券管理仓储-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRep
        {
            get
            {
                return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
            }
        }

        /// <summary>
        /// 券库存-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRep
        {
            get
            {
                return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
            }
        }

        #endregion

        /// <summary>
        /// 获取发券任务中，所有不重复的MallID
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMallID()
        {
            return await base.DistinctAsync<long>(x => x.MallID, null);
        }


        /// <summary>
        /// 查询指定的后台发券模板
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> GetByID(long id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            return await GetAsync(filter);
        }

        //#region 查找并更改
        ///// <summary>
        ///// 查找并更改（把排队中的更改为投放中）
        ///// </summary>
        ///// <param name="status"></param>
        ///// <param name="opearId"></param>
        ///// <param name="opearater"></param>
        ///// <returns></returns>
        //public async Task<MPPutInCouponRule> ModifyStatus(long opearId, string opearater)
        //{
        //    var filter = Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Queue);
        //    var update = Update.Set(nameof(MPPutInCouponRule.PutInState), MPPutInState.HaveInHand).Set(nameof(MPPutInCouponRule.UpdateID), opearId).Set(nameof(MPPutInCouponRule.UpdateName), opearater).Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);
        //    return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(MPPutInCouponInfo.ID)));
        //}

        //#endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(MPPutInCouponRule entity)
        {
            await base.InsertAsync(entity);
            //新增日志
            await olRepAsync.Add(new OperatingLog() { ContentAfter = entity, MallID = entity.MallID, OperatingID = entity.CreateID, OperatingName = entity.CreateName, OperatingTime = entity.CreateTime, TableName = TableName, Type = Enum.LogType.Add });
        }

        #endregion

        #region 后台分页查询

        /// <summary>
        /// 后台分页查询
        /// </summary>
        /// <param name="entity">后台发券模板实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="couponName">券名称</param>
        /// <param name="couponRuleNo">券编号</param>
        /// <param name="putInTimeEnd_Begin">投放结束时间[开始]</param>
        /// <param name="putInTimeEnd_End">投放结束时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<MPPutInCouponRule>, long>> GetPageList(MPPutInCouponRule entity, DateTime createTimeBegin, DateTime createTimeEnd, string couponName, string couponRuleNo, DateTime putInTimeEnd_Begin, DateTime putInTimeEnd_End, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(entity, createTimeBegin, createTimeEnd, couponName, couponRuleNo, putInTimeEnd_Begin, putInTimeEnd_End);

            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.UpdateTime), skip: skip);

            return new Tuple<List<MPPutInCouponRule>, long>(dataList, count);
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="entity">后台发券模板实体</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <param name="isCount">是否统计当前条件下数据的数量</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="couponName">券名称</param>
        /// <param name="couponRuleNo">券编号</param>
        /// <param name="putInTimeEnd_Begin">投放结束时间[开始]</param>
        /// <param name="putInTimeEnd_End">投放结束时间[结束]</param>
        /// <returns></returns>
        private FilterDefinition<MPPutInCouponRule> GetSelectWhere(MPPutInCouponRule entity, DateTime createTimeBegin, DateTime createTimeEnd, string couponName, string couponRuleNo, DateTime putInTimeEnd_Begin, DateTime putInTimeEnd_End)
        {
            var filter = Filter.And(Filter.Eq(nameof(MPPutInCouponRule.MallID), entity.MallID));

            if (entity.ID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponRule.ID), entity.ID));
            }

            if (entity.CreateID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponRule.CreateID), entity.CreateID));
            }

            if (!string.IsNullOrEmpty(entity.Title))
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(entity.Title), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(MPPutInCouponRule.Title), new BsonRegularExpression(regexString)));
            }

            if (entity.IsRightAway != null)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponRule.IsRightAway), entity.IsRightAway));
            }

            if (entity.PutInState != Enum.MPPutInState.None)
            {
                if (entity.PutInState == MPPutInState.AllFail || entity.PutInState == MPPutInState.PartSuccess || entity.PutInState == MPPutInState.Success)
                {
                    filter = Filter.And(filter, Filter.Or(Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.AllFail), Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.PartSuccess), Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Success)));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponRule.PutInState), entity.PutInState));
                }
            }

            if (entity.ThirdType != MpPutInCouponType.None)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ThirdType == entity.ThirdType));
            }

            if (!string.IsNullOrEmpty(couponName))
            {
                filter = Filter.And(filter, Filter.ElemMatch<MPPutInInfo>(x => x.PICMList, f => f.CouponName.Contains(couponName)));
            }

            if (!string.IsNullOrEmpty(couponRuleNo))
            {
                filter = Filter.And(filter, Filter.ElemMatch<MPPutInInfo>(x => x.PICMList, f => f.CouponRuleNo.Contains(couponRuleNo)));
            }

            if (createTimeBegin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(MPPutInCouponRule.CreateTime), createTimeBegin));
            }

            if (createTimeEnd > DateTime.MinValue && createTimeEnd > createTimeBegin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(MPPutInCouponRule.CreateTime), createTimeEnd));
            }

            if (putInTimeEnd_Begin > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(MPPutInCouponRule.PutInTimeEnd), putInTimeEnd_Begin));
            }

            if (putInTimeEnd_End > DateTime.MinValue && putInTimeEnd_End > putInTimeEnd_Begin)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(MPPutInCouponRule.PutInTimeEnd), putInTimeEnd_End));
            }

            return filter;
        }

        #endregion

        #region 更新券模板投放数据

        /// <summary>
        /// 更新券模板投放数据
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="mpPutInInfo">投放ID集合</param>
        /// <param name="title">后台发券模板标题</param>
        /// <param name="desc">后台发券备注</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public Task UpdateCouponPutIn(long mppicrID, MPPutInInfo mpPutInInfo, string title, string desc, long updateID, string updateName)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID));

            var update = Update
                .Push(x => x.PICMList, mpPutInInfo)
                .Set(nameof(MPPutInCouponRule.Title), title)
                .Set(nameof(MPPutInCouponRule.Desc), desc)
                .Set(nameof(MPPutInCouponRule.UpdateID), updateID)
                .Set(nameof(MPPutInCouponRule.UpdateName), updateName)
                .Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);

            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        //public async Task<MPPutInCouponRule> FindAndUpdate(long id)
        //{
        //    var filter = Filter.Eq(nameof(MPPutInCouponRule.ID), id) & Filter.Eq(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.Queue);
        //    var update = Update.Set(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.HaveInHand);
        //    return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        //}

        public async Task<MPPutInCouponRule> FindAndUpdate(IEnumerable<long> mallIDList)
        {
            var filter = Filter.In(nameof(MPPutInCouponRule.MallID), mallIDList);
            filter = Filter.And(filter, Filter.Eq(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.Queue));
            var update = Update.Set(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.HaveInHand);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #region 修改后台发券状态

        /// <summary>
        /// 修改后台发券状态
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="putInState">后台发券状态</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> UpdatePutInState(long mppicrID, MPPutInState putInState, long updateID, string updateName, long mallID)
        {
            var update = Update.Set(nameof(MPPutInCouponRule.PutInState), putInState)
                .Set(nameof(MPPutInCouponRule.UpdateID), updateID)
                .Set(nameof(MPPutInCouponRule.UpdateName), updateName)
                .Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);
            var filter = Filter.Empty;
            switch (putInState)
            {
                case MPPutInState.HaveInHand:
                    update = update.Set(nameof(MPPutInCouponRule.PutInTimeBegin), DateTime.Now);
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Queue));
                    break;
                case MPPutInState.Queue:
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Ready));
                    break;
                case MPPutInState.Lock:
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Ready));
                    break;
                case MPPutInState.Ready:
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                     Filter.Or(
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Lock),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.ThirdMPLoading))); ;//增加处理中可以跳转待投放的逻辑 
                    break;
                case MPPutInState.AllFail:
                case MPPutInState.PartSuccess:
                case MPPutInState.Success:
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.HaveInHand));
                    break;
                case MPPutInState.ThirdMPWaitLoad://只能是Lock状态才能改成待处理
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.Lock));
                    break;
                case MPPutInState.ThirdMPLoading://待处理可以跳转至处理中
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.ThirdMPWaitLoad));
                    break;

                case MPPutInState.ThirdMPFail://待处理可以跳转成处理失败
                    filter = Filter.And(
                    Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                    Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.ThirdMPLoading));
                    break;
            }

            //更新状态
            var result = await this.FindOneAndUpdateAsync(filter, update);

            #region 记录日志并返回结果

            var contentAfter = string.Format("后台发券模板ID为【{0}】的数据，把投放状态更新为【{1}({2})】", mppicrID, (int)putInState, putInState.Description());
            if (result == null || result.PutInState != putInState)
            {
                #region 新增日志

                await olRepAsync.Add(new OperatingLog()
                {
                    ContentAfter = contentAfter + "失败",
                    MallID = mallID,
                    OperatingID = updateID,
                    OperatingName = updateName,
                    OperatingTime = DateTime.Now,
                    TableName = TableName,
                    Type = LogType.UpdateState
                });

                #endregion
                return result;
            }
            else
            {
                #region 新增日志

                await olRepAsync.Add(new OperatingLog()
                {
                    ContentAfter = contentAfter + "成功",
                    MallID = result.MallID,
                    OperatingID = updateID,
                    OperatingName = updateName,
                    OperatingTime = DateTime.Now,
                    TableName = TableName,
                    Type = LogType.UpdateState
                });

                #endregion
                return result;
            }

            #endregion
        }

        #endregion

        #region 修改标题

        /// <summary>
        /// 修改标题
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="title">后台发券模板标题</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public Task UpdateTitle(long mppicrID, string title, string desc, long updateID, string updateName)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID));
            var update = Update
                .Set(nameof(MPPutInCouponRule.Title), title)
                .Set(nameof(MPPutInCouponRule.Desc), desc)
                .Set(nameof(MPPutInCouponRule.UpdateID), updateID)
                .Set(nameof(MPPutInCouponRule.UpdateName), updateName)
                .Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);
            return this.UpdateOneAsync(filter, update);
        }

        #endregion

        #region 删除单个券模板投放数据

        /// <summary>
        /// 删除单个券模板投放数据
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public Task<MPPutInCouponRule> DeleteCouponPutIn(long mppicrID, long picmID, long updateID, string updateName)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                Filter.ElemMatch<MPPutInInfo>(x => x.PICMList, f => f.PutInCouponManageID == picmID));

            var update = Update
                .Set(nameof(MPPutInCouponRule.PICMList) + ".$." + nameof(MPPutInInfo.State), State.Deleted)
                .Set(nameof(MPPutInCouponRule.PutInState), MPPutInState.Lock)
                .Set(nameof(MPPutInCouponRule.UpdateID), updateID)
                .Set(nameof(MPPutInCouponRule.UpdateName), updateName)
                .Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);

            return this.FindOneAndUpdateAsync(filter, update);
        }

        ///// <summary>
        ///// 批量删除券模板投放数据
        ///// </summary>
        ///// <param name="mppicrID">后台发券模板ID</param>
        ///// <param name="picmID">投放ID</param>
        ///// <param name="updateID">最后修改人ID</param>
        ///// <param name="updateName">最后修改人姓名</param>
        ///// <returns></returns>
        //public Task DeleteCouponPutInBatchOld(long mppicrID, List<long> picmIDs, long updateID, string updateName)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
        //        Filter.ElemMatch<MPPutInInfo>(x => x.PICMList, f => picmIDs.Contains(f.PutInCouponManageID)));

        //    var update = Update
        //        .Set(nameof(MPPutInCouponRule.PICMList) + ".$." + nameof(MPPutInInfo.State), State.Deleted)
        //        .Set(nameof(MPPutInCouponRule.PutInState), MPPutInState.Lock)
        //        .Set(nameof(MPPutInCouponRule.UpdateID), updateID)
        //        .Set(nameof(MPPutInCouponRule.UpdateName), updateName)
        //        .Set(nameof(MPPutInCouponRule.UpdateTime), DateTime.Now);

        //    return this.UpdateManyAsync(filter: filter, update: update);
        //}
        /// <summary>
        /// 批量删除券模板投放数据  - 解决UpdateManyAsycn更新多条数据时，近更新成功一条数据的异常
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public async Task DeleteCouponPutInBatch(long mppicrID, List<long> picmIDs, long updateID, string updateName)
        {
            foreach (var item in picmIDs)
            {
                await DeleteCouponPutIn(mppicrID, item, updateID, updateName);
            }
        }

        #endregion

        //#region 更新投放成功的数量

        ///// <summary>
        ///// 更新投放成功的数量
        ///// </summary>
        ///// <param name="mppicrID">后台发券模板ID</param>
        ///// <returns></returns>
        //public Task<MPPutInCouponRule> UpdateSuccessCount(long mppicrID)
        //{
        //    var filter = Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID);
        //    var update = Update.Inc(nameof(MPPutInCouponRule.SuccessCount), 1);
        //    return this.FindOneAndUpdateAsync(filter, update);
        //}

        //#endregion

        #region 更新投放失败的数量

        /// <summary>
        /// 更新投放失败的数量
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="errorCount">失败数量</param>
        /// <returns></returns>
        public Task<MPPutInCouponRule> UpdateFailCount(long mppicrID, int errorCount = 1)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID);
            var update = Update.Inc(nameof(MPPutInCouponRule.FailCount), errorCount);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 记录总的需要发放的券数量
        /// <summary>
        /// 记录总的需要发放的券数量
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="sumSendCount">总的需要发放的券数量</param>
        /// <returns></returns>
        public async Task RecordSumSendCount(long mppicrID, int sumSendCount)
        {
            var filter = Filter.Where(x => x.ID == mppicrID);
            var update = Update.Set(x => x.SumSendCount, sumSendCount);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 更新投放异常数据数量

        /// <summary>
        /// 更新投放异常数据数量
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="count">异常数据数量</param>
        /// <returns></returns>
        public Task<MPPutInCouponRule> UpdateExceptionCount(long mppicrID, int count)
        {
            var filter = Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID);
            var update = Update.Inc(nameof(MPPutInCouponRule.ExceptionCount), count);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新投放结束时间与状态

        /// <summary>
        /// 更新投放结束时间与状态
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="putInState">投放状态</param>
        /// <returns></returns>
        public Task<MPPutInCouponRule> UpdatePutInStopInfo(long mppicrID, MPPutInState putInState)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                 Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.HaveInHand));
            var update = Update
                .Set(nameof(MPPutInCouponRule.PutInTimeEnd), DateTime.Now)
                .Set(nameof(MPPutInCouponRule.PutInState), putInState);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        ///// <summary>
        ///// 回收后台发券投放失败的库存
        ///// </summary>
        ///// <param name="MallID"></param>
        ///// <param name="MPPutInCouponRuleID"></param>
        ///// <param name="userID"></param>
        ///// <param name="userName"></param>
        ///// <returns></returns>
        //public async Task RecyclingMPPutInStore(long MallID, long MPPutInCouponRuleID, long userID, string userName)
        //{
        //    //先查询当前的数据
        //    var filter = Filter.Eq(nameof(MPPutInCouponRule.ID), MPPutInCouponRuleID) & Filter.Eq(nameof(MPPutInCouponRule.MallID), MallID);
        //    var mpc = await this.GetAsync(filter);
        //    foreach (var item in mpc.PICMList)
        //    {
        //        //回收投放库存
        //        var picm = await picmRep.RecyclingStoreCount(item.PutInCouponManageID, MallID, userID, userName);

        //        //然后再去回收库存数据
        //        await cvrRep.OperatingStoreCount(picm.CardVoucherRuleID, -picm.StoreOverGount, MallID, userID, userName);
        //    }
        //}

        /// <summary>
        /// 删除单个券模板投放数据
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="updateID">最后修改人ID</param>
        /// <param name="updateName">最后修改人姓名</param>
        /// <returns></returns>
        public async Task UpdatePICMRuleID(long mppicrID, long picmID, long cardVoucherID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(MPPutInCouponRule.ID), mppicrID),
                Filter.ElemMatch<MPPutInInfo>(x => x.PICMList, f => f.PutInCouponManageID == picmID));

            var update = Update
                .Set(nameof(MPPutInCouponRule.PICMList) + ".$." + nameof(MPPutInInfo.CardVoucherID), cardVoucherID);

            await UpdateOneAsync(filter, update);
        }
    }
}
