using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository
{
    /// <summary>
    /// 后台发券任务表 - 异步仓储
    /// </summary>
    public class MPPutInCouponRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<MPPutInCouponRule, long>
    {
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

        #region 根据ID获取对应实体
        /// <summary>
        /// 根据ID获取对应实体
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> GetByID(long id)
        {
            return await GetAsync(id);
        }
        #endregion

        /// <summary>
        /// 根据一批ID获取对应的标题信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<MPPutInCouponRule>> GetListByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.Title).Include(x => x.PutInTimeEnd);

            return await GetListAsync(filter, projection);
        }

        #region 更新发券结果
        /// <summary>
        /// 更新发券结果
        /// </summary>
        /// <param name="id">后台发券模板任务主键ID</param>
        /// <param name="successCount">发放成功的数量</param>
        /// <param name="failCount">发放失败的数量</param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> UpdateSend(long id, int successCount, int failCount)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.SuccessCount, successCount)
                .Inc(x => x.FailCount, failCount);

            var mppicr = await FindOneAndUpdateAsync(filter, update);

            //如果是发放最后一批券，则将当前 后台发券任务投放结果置为完成
            return await UpdateSendState(mppicr);
        }

        #region 更新后台发券模板任务的最终发放状态
        /// <summary>
        /// 更新后台发券模板任务的最终发放状态
        /// </summary>
        /// <param name="mppicr">后台发券模板任务实体</param>
        /// <returns></returns>
        private async Task<MPPutInCouponRule> UpdateSendState(MPPutInCouponRule mppicr)
        {
            if (mppicr == null) { return mppicr; }

            //看是否为最后一批发券（最后一批券发完后更新 后台发券模板任务的总状态）
            if (mppicr.ExceptionCount + mppicr.FailCount + mppicr.SuccessCount >= mppicr.SumSendCount)
            {
                MPPutInState putInState = GetPutInState(mppicr);

                var filter = Filter.Where(x => x.ID == mppicr.ID);
                var update = Update.Set(x => x.PutInTimeEnd, DateTime.Now).Set(x => x.PutInState, putInState);

                return await FindOneAndUpdateAsync(filter, update);
            }
            else
            {
                return mppicr;
            }
        }
        #endregion

        #region 获取后台发券任务的投放状态
        /// <summary>
        /// 获取后台发券任务的投放状态
        /// </summary>
        /// <param name="mppicr">后台发券模板任务实体</param>
        /// <returns></returns>
        private MPPutInState GetPutInState(MPPutInCouponRule mppicr)
        {
            MPPutInState putInState = MPPutInState.Success;
            if (mppicr.SuccessCount == 0)
            {
                putInState = MPPutInState.AllFail;
            }
            else if (mppicr.ExceptionCount > 0 || mppicr.FailCount > 0)
            {
                putInState = MPPutInState.PartSuccess;
            }

            return putInState;
        }
        #endregion

        #endregion
        /// <summary>
        /// 获取一个待执行的后台发券任务
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> FindAndUpdate()
        {
            var filter = Filter.Eq(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.Queue);
            var update = Update.Set(nameof(MPPutInCouponRule.PutInState), Enum.MPPutInState.HaveInHand);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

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
    }
}
