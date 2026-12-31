using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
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

        #region 恢复一个使用掉的VCode[发券失败退回专用]

        /// <summary>
        /// 恢复一个使用掉的VCode[发券失败退回专用]
        /// </summary>
        /// <param name="tpvcID">第三方VCodeID</param>
        /// <returns></returns>
        public Task<ThirdPartyVCode> RestoreVCode(string tpvcID)
        {
            var filter = Filter.And(Filter.Eq(nameof(ThirdPartyVCode.ID), tpvcID));
            var update = Update
                .Set(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal)
                .Set(nameof(ThirdPartyVCode.CardVoucherInfoID), 0)
                .Set(nameof(ThirdPartyVCode.UsageTime), DateTime.MinValue);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 恢复一批使用掉的VCode[发券失败退回专用]

        /// <summary>
        /// 恢复一批使用掉的VCode[发券失败退回专用]
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cviIDList">券ID集合</param>
        /// <returns></returns>
        public Task RestoreVCode(long mallID, List<long> cviIDList)
        {
            var filter = Filter.And(
                Filter.In(nameof(ThirdPartyVCode.CardVoucherInfoID), cviIDList),
                Filter.Eq(nameof(ThirdPartyVCode.MallID), mallID));
            var update = Update
                .Set(nameof(ThirdPartyVCode.UseState), UseCouponState.Normal)
                .Set(nameof(ThirdPartyVCode.UsageTime), DateTime.MinValue);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region VCode绑定券

        /// <summary>
        /// VCode绑定券
        /// </summary>
        /// <param name="tpvcID">第三方券码ID</param>
        /// <param name="cviID">券ID</param>
        /// <returns></returns>
        public Task<ThirdPartyVCode> BindCoupon(string tpvcID, long cviID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ThirdPartyVCode.ID), tpvcID),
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
        /// 查询VCode集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vCodeList">验证码集合</param>
        /// <returns></returns>
        public Task<List<ThirdPartyVCode>> GetListVCodes(long mallID, IEnumerable<string> vCodeList)
        {
            return base.GetListAsync(x => x.MallID == mallID && vCodeList.Contains(x.VCode));
        }

        /// <summary>
        /// 查询已使用的VCode集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vCodeList">验证码集合</param>
        /// <returns></returns>
        public Task<List<ThirdPartyVCode>> GetListVCodesAndUse(long mallID, IEnumerable<string> vCodeList)
        {
            return base.GetListAsync(x => x.MallID == mallID && vCodeList.Contains(x.VCode) && x.UseState == UseCouponState.Used);
        }

        /// <summary>
        /// 查询VCode[撤销核销接口专用]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<List<ThirdPartyVCode>> GetVCodeList(List<CouponInfo_CancelVerifiParam> param)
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

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> Add(ThirdPartyVCode tpvc)
        {
            tpvc.ID = tpvc.MallID + tpvc.VCode;
            var result = await this.GetAsync(tpvc.ID);
            if (result == null)
            {
                await this.InsertAsync(tpvc, WriteConcern.Acknowledged);

                ////新增日志（耗性能，暂时不要）
                //await olra.Add(new OperatingLog() { ContentAfter = tpvc, MallID = tpvc.MallID, OperatingID = tpvc.ImportID, OperatingName = tpvc.ImportName, OperatingTime = tpvc.ImportTime, TableName = TableName, Type = LogType.Import });
            }
            else
            {
                if (result.State == State.Normal || result.UseState != UseCouponState.Normal)
                {
                    //数据量比较大时，直接 throw ex 会有性能问题（葛炼 2018-06-25）
                    //var ex = new DataExistException("数据已经存在");
                    //throw ex;
                    return false;

                }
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

                ////新增日志（耗性能，暂时不要）
                //await olra.Add(new OperatingLog() { ContentAfter = updateResult, ContentBefore = result, MallID = tpvc.MallID, OperatingID = tpvc.ImportID, OperatingName = tpvc.ImportName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.ImportDeleteRecovery });
            }
            return true;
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
            await olra.Add(new OperatingLog() { ContentAfter = msg, MallID = mallID, OperatingID = updateID, OperatingName = updateName, OperatingTime = DateTime.Now, TableName = TableName, Type = LogType.UpdateState });
            return data;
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
