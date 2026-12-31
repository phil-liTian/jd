using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 操作记录
    /// </summary>
    [DependencyIoc(typeof(CatOperationRecordService))]
    public class CatOperationRecordService
    {
        /// <summary>
        /// 猫管家操作记录仓储
        /// </summary>
        private CatOperationRecordRespository catOperationAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatOperationRecordRespository>(); }
        }

        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository catOptRes
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatOptCouponRespository>();
            }
        }

        /// <summary>
        /// 操作记录新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(CatOperationRecord entity)
        {
            return await catOperationAsync.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 操作记录列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="opType">操作类型</param>
        /// <param name="startTime">操作开始时间</param>
        /// <param name="endTime">操作结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatOperationRecord>, long>> GetList_Async(long mallId,long catSendID, CatOperatorType? opType, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            return await catOperationAsync.GetList_Async(mallId: mallId,catSendID: catSendID, opType: opType, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 新增操作记录
        /// </summary>
        /// <param name="entity">发券对象</param>
        /// <param name="opType">操作类型</param>
        /// <param name="opTotal">操作数量</param>
        /// <param name="operatorID">操作人ID</param>
        /// <param name="operatorName">操作人名称</param>
        /// <param name="userName">增加减少人</param>
        /// <returns></returns>
        public async Task AddOpeartionRecord(CatSendCoupon entity, CatOperatorType opType, int opTotal, long operatorID, string operatorName, string userName = "")
        {
            var operationRecordModel = new CatOperationRecord();
            operationRecordModel.CatSendID = entity.ID;
            operationRecordModel.CardVoucherRuleID = entity.CardVoucherRuleID;
            operationRecordModel.CardVoucherRuleName = entity.CardVoucherRuleName;
            operationRecordModel.CardVoucherRuleNO = entity.CardVoucherRuleNO;
            operationRecordModel.MallID = entity.MallID;
            operationRecordModel.OperatorID = operatorID;
            operationRecordModel.OperatorName = operatorName;
            operationRecordModel.OperatorTotal = opTotal;
            operationRecordModel.OperatorType = opType;
            operationRecordModel.OperatTime = DateTime.Now;
            operationRecordModel.Verification = entity.Verification;
            if (opType == CatOperatorType.AddUser || opType == CatOperatorType.ReduceUser)
            {
                operationRecordModel.VerificationName = userName;
            }
            else
            {
                operationRecordModel.VerificationName = entity.Verification == VerificationType.MallVerification ? (string.Join(",", entity.JoinMallUserIDList.Select(o => o.UName).ToList())) : entity.JoinShop.Name;
            }
            await catOperationAsync.Insert_Async(entity: operationRecordModel);
        }

    }
}
