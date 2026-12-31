using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.Import;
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
    /// 第三方VCode-异步仓储
    /// </summary>
    public class ThirdPartyVCodeRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<ThirdPartyVCode, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(ThirdPartyVCode);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 分页查询

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<ThirdPartyVCode>, long>> GetPageList(ThirdPartyVCode tpvc, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(tpvc, createTimeBegin, createTimeEnd);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ImportTime), skip: skip);
            return new Tuple<List<ThirdPartyVCode>, long>(dataList, count);
        }

        #endregion

        #region 查询VCode是否已经存在

        /// <summary>
        /// 查询VCode是否已经存在
        /// </summary>
        /// <param name="vcodeList">第三方验证码集合</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrid">卡券模板ID</param>
        /// <returns></returns>
        public async Task<List<ThirdPartyVCode>> GetList(List<VCode> vcodeList, long mallID, long cvrid)
        {
            var filter = Filter.And(Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID));
            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.CVRID), cvrid));
            foreach (var item in vcodeList)
            {
                filter = Filter.Or(filter, Filter.Eq(nameof(ThirdPartyVCode.VCode), item.Code));
            }
            return await this.GetListAsync(filter: filter, limit: 10000000);
        }

        #endregion

        #region 获取查询条件

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <returns></returns>
        private FilterDefinition<ThirdPartyVCode> GetSelectWhere(ThirdPartyVCode tpvc, DateTime? createTimeBegin, DateTime? createTimeEnd)
        {
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo.MallID), tpvc.MallID));

            if (tpvc.CardVoucherInfoID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.CardVoucherInfoID), tpvc.CardVoucherInfoID));
            }

            if (tpvc.CardVoucherRuleID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.CardVoucherRuleID), tpvc.CardVoucherRuleID));
            }

            if (!string.IsNullOrEmpty(tpvc.RuleNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.RuleNo), tpvc.RuleNo));
            }

            if (((int)tpvc.Type) > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.Type), tpvc.Type));
            }

            if (tpvc.UseState > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.UseState), tpvc.UseState));
            }

            if (!string.IsNullOrEmpty(tpvc.VCode))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.VCode), tpvc.VCode));
            }

            if (createTimeBegin.HasValue && createTimeBegin.Value > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(ThirdPartyVCode.ImportTime), createTimeBegin.Value));
            }

            if (createTimeEnd.HasValue && createTimeEnd.Value > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(ThirdPartyVCode.ImportTime), createTimeEnd.Value));
            }

            if (!string.IsNullOrEmpty(tpvc.BatchNumber))
            {
                filter = Filter.And(filter, Filter.Gte(nameof(ThirdPartyVCode.BatchNumber), tpvc.BatchNumber));
            }

            if (tpvc.State > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ThirdPartyVCode.State), tpvc.State));
            }

            return filter;
        }

        #endregion

        #region 逻辑删除

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="vcode">验证码</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<ThirdPartyVCode> LogicalDelete(long cvrID, string vcode, long updateID, string updateName, long mallID)
        {
            if (string.IsNullOrEmpty(vcode) || cvrID < 1 || mallID < 1)
            {
                return null;
            }
            var filter = Filter.And(
                 Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID),
                 Filter.Eq(nameof(CardVoucherRule.CVRID), cvrID),
                 Filter.Eq(nameof(ThirdPartyVCode.VCode), vcode),
                 Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                 Filter.Eq(nameof(ThirdPartyVCode.State), State.Normal));

            UpdateDefinition<ThirdPartyVCode> update = Update
                .Set(nameof(ThirdPartyVCode.State), State.Deleted);
            //修改数据
            var data = await this.FindOneAndUpdateAsync(filter: filter, update: update);
            var msg = string.Format("把券模板ID为【{0}】、VCode为【{1}】、MallID为【{2}】的数据状态改为删除", cvrID, vcode, mallID);
            //新增日志 
            await olra.Add(new OperatingLog() { ContentAfter = msg, MallID = mallID, OperatingID = updateID, OperatingName = updateName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.UpdateState });
            return data;
        }


        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<bool> LogicalDelete(long cvrID, long updateID, string updateName, long mallID)
        {
            Result result = new Result();
            if (cvrID < 1 || mallID < 1)
            {
                return false;
            }
            var filter = Filter.And(
                 Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID),
                 Filter.Eq(nameof(CardVoucherRule.CVRID), cvrID),
                 Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                 Filter.Eq(nameof(ThirdPartyVCode.State), State.Normal));

            UpdateDefinition<ThirdPartyVCode> update = Update
                .Set(nameof(ThirdPartyVCode.State), State.Deleted);
            //修改数据
            var data = await this.UpdateManyAsync(filter: filter, update: update);
            var msg = string.Format("把券模板ID为【{0}】、MallID为【{1}】的数据状态改为删除", cvrID, mallID);
            //新增日志 
            await olra.Add(new OperatingLog() { ContentAfter = msg, MallID = mallID, OperatingID = updateID, OperatingName = updateName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.UpdateState });
            return true;
        }

        #endregion

        #region 批量新增

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="tpvcList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddList(List<ThirdPartyVCode> tpvcList)
        {
            //设定新增后等待数据返回消息之后再继续
            //await this.InsertBatchAsync(tpvcList, WriteConcern.Acknowledged);
            await this.InsertBatchAsync(tpvcList);

            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = tpvcList, MallID = tpvcList[0].MallID, OperatingID = tpvcList[0].ImportID, OperatingName = tpvcList[0].ImportName, OperatingTime = tpvcList[0].ImportTime, TableName = TableName, Type = Enum.LogType.Import });
        }

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(ThirdPartyVCode tpvc)
        {
            tpvc.ID = tpvc.MallID + tpvc.VCode;

            var result = await this.GetAsync(tpvc.ID);
            if (result == null)
            {
                await this.InsertAsync(tpvc, WriteConcern.Acknowledged);

                //新增日志
                await olra.Add(new OperatingLog() { ContentAfter = tpvc, MallID = tpvc.MallID, OperatingID = tpvc.ImportID, OperatingName = tpvc.ImportName, OperatingTime = tpvc.ImportTime, TableName = TableName, Type = Enum.LogType.Import });
            }
            else
            {
                if (result.State == State.Normal || result.UseState != UseCouponState.Normal)
                {
                    var ex = new DataExistException("数据已经存在");
                    throw ex;
                }
                else
                {
                    var filter = Filter.And(
                         Filter.Eq(nameof(ThirdPartyVCode.ID), tpvc.ID),
                         Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                         Filter.Eq(nameof(ThirdPartyVCode.State), State.Deleted));
                    var update = Update.Set(nameof(ThirdPartyVCode.State), State.Normal)
                        .Set(nameof(ThirdPartyVCode.CardVoucherRuleID), tpvc.CardVoucherRuleID)
                        .Set(nameof(ThirdPartyVCode.ImportID), tpvc.ImportID)
                        .Set(nameof(ThirdPartyVCode.ImportName), tpvc.ImportName)
                        .Set(nameof(ThirdPartyVCode.ImportTime), tpvc.ImportTime)
                        .Set(nameof(ThirdPartyVCode.RuleNo), tpvc.RuleNo)
                        .Set(nameof(ThirdPartyVCode.Type), tpvc.Type)
                        .Set(nameof(ThirdPartyVCode.BatchNumber), tpvc.BatchNumber);
                    var updateResult = await this.FindOneAndUpdateAsync(filter, update);

                    //新增日志 
                    await olra.Add(new OperatingLog() { ContentAfter = updateResult, ContentBefore = result, MallID = tpvc.MallID, OperatingID = tpvc.ImportID, OperatingName = tpvc.ImportName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.ImportDeleteRecovery });
                }
            }
        }

        #endregion

        #region 通过批次编号查询本批次导入的数据

        /// <summary>
        /// 通过批次编号查询本批次导入的数据
        /// </summary>
        /// <param name="batchNumber">批次编号</param>
        /// <returns></returns>
        public Task<List<ThirdPartyVCode>> GetByBatchNumber(string batchNumber)
        {
            //重主库中读取数据
            return this.GetListAsync(p => p.BatchNumber == batchNumber, x => new { x.VCode }, readPreference: ReadPreference.Primary, limit: 10000000);
            //return await this.GetCollection(new MongoCollectionSettings() { ReadPreference = ReadPreference.Primary }).Find(p => p.BatchNumber == batchNumber).ToListAsync();
        }

        #endregion

        #region 把使用状态改为已使用

        /// <summary>
        /// 把使用状态改为已使用
        /// </summary>
        /// <param name="cviID">卡券ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <returns></returns>
        public async Task<ThirdPartyVCode> UpdateUseState(long cviID, long mallID, long userID, string userName)
        {
            var time = DateTime.Now;
            var filter = Filter.And(
                 Filter.Eq(nameof(CardVoucherInfo.CVIID), cviID),
                 Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                 Filter.Eq(nameof(ThirdPartyVCode.State), State.Normal));
            var update = Update
                .Set(nameof(ThirdPartyVCode.UseState), UseCouponState.Used)
                .Set(nameof(ThirdPartyVCode.UsageTime), time);

            var data = await this.FindOneAndUpdateAsync(filter, update);
            //新增日志
            await olra.Add(new OperatingLog() { ContentAfter = "把卡券ID为【" + cviID + "】的数据状态改为已使用", MallID = mallID, OperatingID = userID, OperatingName = userName, OperatingTime = time, TableName = TableName, Type = Enum.LogType.UpdateState });
            return data;
        }

        #endregion

        #region 恢复删除的VCode

        /// <summary>
        /// 恢复删除的VCode
        /// </summary>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="vcode">vcode</param>
        /// <param name="updateID">操作人ID</param>
        /// <param name="updateName">操作人姓名</param>
        /// <returns></returns>
        public async Task<ThirdPartyVCode> RecoveryDeleteVCode(long cvrID, long mallID, string vcode, long updateID, string updateName)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID),
                 Filter.Eq(nameof(CardVoucherRule.CVRID), cvrID),
                 Filter.Eq(nameof(ThirdPartyVCode.VCode), vcode),
                 Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                 Filter.Eq(nameof(ThirdPartyVCode.State), State.Deleted));
            var update = Update.Set(nameof(ThirdPartyVCode.State), State.Normal);
            //修改数据
            var data = await this.FindOneAndUpdateAsync(filter: filter, update: update);
            var msg = string.Format("把券模板ID为【{0}】、VCode为【{1}】、MallID为【{2}】的数据从删除状态改为正常状态", cvrID, vcode, mallID);
            //新增日志 
            await olra.Add(new OperatingLog() { ContentAfter = msg, MallID = mallID, OperatingID = updateID, OperatingName = updateName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.UpdateState });
            return data;
        }

        #endregion

        #region 获取一个未使用的VCode

        /// <summary>
        /// 获取一个未使用的VCode
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">卡券模板ID</param>
        /// <returns></returns>
        public Task<ThirdPartyVCode> GetVCode(long mallID, long cvrID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyVCode.CardVoucherRuleID), cvrID),
                Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal),
                Filter.Eq(nameof(ThirdPartyVCode.State), State.Normal));
            var update = Update
                .Set(nameof(ThirdPartyVCode.UseState), UseCouponState.Used)
                .Set(nameof(ThirdPartyVCode.UsageTime), DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region VCode绑定券ID

        /// <summary>
        /// VCode绑定券ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cviID">券ID</param>
        /// <param name="vcode">VCode【验证码】</param>
        /// <returns></returns>
        public Task<ThirdPartyVCode> VCodeBindCVIID(long mallID, long cviID, string vcode)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID),
                Filter.Eq(nameof(ThirdPartyVCode.VCode), vcode),
                Filter.Eq(nameof(ThirdPartyVCode.UseState), UseCouponState.Used),
                Filter.Eq(nameof(ThirdPartyVCode.State), State.Normal));
            var update = Update.Set(nameof(ThirdPartyVCode.CardVoucherInfoID), cviID);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 查询VCode

        /// <summary>
        /// 查询VCode
        /// </summary>
        /// <param name="MallID">商场ID</param>
        /// <param name="VCode">验证码</param>
        /// <returns></returns>
        public Task<ThirdPartyVCode> GetVCode(long MallID, string VCode)
        {
            var filter = Filter.And(
               Filter.Eq(nameof(ThirdPartyVCode.MallID), MallID),
               Filter.Eq(nameof(ThirdPartyVCode.VCode), VCode));
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 查询VCode[撤销核销接口专用]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<List<ThirdPartyVCode>> GetVCodeList(List<CouponInfo_CancelVerification_Param> param)
        {
            var filter = Filter.Empty;

            int i = 0;

            foreach (var item in param)
            {
                if (i == 0)
                {
                    filter = Filter.And(
                    Filter.Eq(nameof(ThirdPartyVCode.MallID), item.MallID),
                    Filter.Eq(nameof(ThirdPartyVCode.VCode), item.VCode));
                }
                else
                {
                    filter = Filter.Or(filter, Filter.And(
                   Filter.Eq(nameof(ThirdPartyVCode.MallID), item.MallID),
                   Filter.Eq(nameof(ThirdPartyVCode.VCode), item.VCode)));
                }
                i++;
            }

            return this.GetListAsync(filter);
        }

        #endregion
    }

    /// <summary>
    /// 数据已经存在异常
    /// </summary>
    public class DataExistException : ApplicationException
    {
        /// <summary>  
        /// 默认构造函数  
        /// </summary>  
        public DataExistException() { }
        public DataExistException(string message)
        : base(message)
        { }
        public DataExistException(string message, Exception inner)
        : base(message, inner)
        { }
    }
}
