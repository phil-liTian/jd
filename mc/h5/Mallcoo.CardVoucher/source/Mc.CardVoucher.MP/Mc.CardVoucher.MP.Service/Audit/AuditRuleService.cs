using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Audit;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service.Common;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Audit
{
    /// <summary>
    /// 券模板审核service
    /// </summary>
    public class AuditRuleService
    {
        #region GetInstance
        private static Lazy<AuditRuleService> _lazy => new Lazy<AuditRuleService>(() => { return new AuditRuleService(); });
        public static AuditRuleService GetInstance => _lazy.Value;
        private AuditRuleService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券模板审核记录仓储实例
        /// </summary>
        private AuditRuleRecordRepositoryAsync AuditRuleRecordRep => RepositoryContainer.Resolve<AuditRuleRecordRepositoryAsync>();

        /// <summary>
        /// 券模板审核更正记录仓储实例
        /// </summary>
        private RuleAuditModifyRecordRepositoryAsync RuleAuditModifyRecordRep => RepositoryContainer.Resolve<RuleAuditModifyRecordRepositoryAsync>();

        /// <summary>
        /// 券模板仓储实例
        /// </summary>
        private CardVoucherRuleRepositoryAsync RuleRep => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 券系统配置仓储
        /// </summary>
        private CouponConfigRepositoryAsync CouponConfigRep => RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();
        #endregion

        #region 券模板审核
        /// <summary>
        /// 券模板审核
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改名</param>
        /// <returns></returns>
        public async Task<Result> Audit(AuditRuleRequest request, long updateID, string updateName)
        {
            //入参及基础数据校验
            Result response = await AuditCheckRequest(request);
            if (response.Code != Code.Success)
            {
                return response;
            }

            //获取当前要操作的券模板
            CardVoucherRule rule = await RuleRep.GetByCVRIDAndMallID(request.RuleID, request.MallID);
            if (rule == null)
            {
                response.Code = Code.DataError;
                response.Message = response.Code.Description();
                return response;
            }

            //变更券模板激活状态
            response = await ChangeRuleActive(request, rule, updateID, updateName);

            return response;
        }

        #region 变更券模板激活状态
        /// <summary>
        /// 变更券模板激活状态
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="rule">券模板实体</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        private async Task<Result> ChangeRuleActive(AuditRuleRequest request, CardVoucherRule rule, long updateID, string updateName)
        {
            Result response = new Result();

            switch (request.ResultStatus)
            {
                //驳回
                case ActiveStatus.Reject:
                    if (rule.ActiveStatus != ActiveStatus.Draft)
                    {
                        response.Code = Code.DataError;
                        response.Message = "当前券模板不在草稿状态，无法进行驳回";
                        return response;
                    }
                    await RuleRep.ChangeActive(request.RuleID, request.MallID, ActiveStatus.Reject, updateID, updateName);
                    break;
                //激活，将券模板置为激活
                case ActiveStatus.Activated:
                    if (rule.ActiveStatus != ActiveStatus.Draft && rule.ActiveStatus != ActiveStatus.Disabled)
                    {
                        response.Code = Code.DataError;
                        response.Message = "当前券模板不在草稿或停用状态，无法进行激活";
                        return response;
                    }
                    await RuleRep.ChangeActive(request.RuleID, request.MallID, ActiveStatus.Activated, updateID, updateName);
                    break;
                //停用，将券模板置为停用
                case ActiveStatus.Disabled:
                    if (rule.ActiveStatus != ActiveStatus.Activated)
                    {
                        response.Code = Code.DataError;
                        response.Message = "当前券模板不在激活状态，无法停用";
                        return response;
                    }
                    await RuleRep.ChangeActive(request.RuleID, request.MallID, ActiveStatus.Disabled, updateID, updateName);
                    break;
            }

            //添加审核记录
            await AuditRuleRecordRep.Add(GetAuditRecordEntity(request, updateID, updateName));

            return response;
        }
        #endregion

        #region 获取审核记录实体
        /// <summary>
        /// 获取审核记录实体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private AuditRuleRecord GetAuditRecordEntity(AuditRuleRequest request, long updateID, string updateName)
        {
            DateTime nowTime = DateTime.Now;
            AuditRuleRecord record = new AuditRuleRecord()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                RuleID = request.RuleID,
                ResultStatus = request.ResultStatus,
                Opinion = request.Opinion,
                //只有驳回的审核才需要处理
                IsProcessed = request.ResultStatus != ActiveStatus.Reject,
                CreateID = updateID,
                CreateName = updateName,
                CreateTime = nowTime,
                UpdateID = updateID,
                UpdateName = updateName,
                UpdateTime = nowTime
            };

            return record;
        }
        #endregion

        #region 审核接口 入参及基础数据校验
        /// <summary>
        /// 审核接口 入参及基础数据校验
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        private async Task<Result> AuditCheckRequest(AuditRuleRequest request)
        {
            Result response = new Result();

            #region 入参校验
            if (request == null || request.MallID <= 0 || request.ShopID <= 0 || request.RuleID <= 0 || request.ResultStatus == Enum.ActiveStatus.None)
            {
                response.Code = Enum.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 如果已经存在待处理的审核记录，则不能再添加审核
            AuditRuleRecord pendingRecord = await AuditRuleRecordRep.GetPending(request.MallID, request.ShopID, request.RuleID);
            if (pendingRecord != null)
            {
                response.Code = Code.DataAlreadyExists;
                response.Message = "已经驳回过，无法再次操作";
                return response;
            }
            #endregion

            return response;
        }
        #endregion

        #endregion

        #region 获取要审核的券模板相关信息
        /// <summary>
        /// 获取要审核的券模板相关信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<Result<GetAuditRuleInfoModel>> GetAuditRuleInfo(GetAuditRuleInfoRequest request)
        {
            Result<GetAuditRuleInfoModel> response = new Result<GetAuditRuleInfoModel>();

            #region 入参校验
            if (request == null || request.MallID <= 0 || request.RuleID <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 获取对应券模板信息
            CardVoucherRule rule = await RuleRep.GetByCVRIDAndMallID(request.RuleID, request.MallID);
            if (rule == null)
            {
                response.Code = Code.DataEmpty;
                response.Message = "未找到对应券模板";
                return response;
            }
            #endregion

            //获取指定券模板对应的最新的一条审核记录
            AuditRuleRecord auditRecord = await AuditRuleRecordRep.GetNewest(request.MallID, request.RuleID);

            //获取该审核记录对应的最新一条修改记录
            RuleAuditModifyRecord ruleModifyRecord = null;
            if (auditRecord != null)
            {
                //ruleModifyRecord = await RuleAuditModifyRecordRep.GetByAudit(auditRecord.ID);
                ruleModifyRecord = await RuleAuditModifyRecordRep.GetByRuleAndNewest(rule.ID);
            }

            //组合结果集
            response.Data = JoinAduitRuleInfoModel(rule, auditRecord, ruleModifyRecord);

            return response;
        }

        #region 组装审核信息结果集
        /// <summary>
        /// 组装审核信息结果集
        /// </summary>
        /// <param name="rule"></param>
        /// <param name="auditRecord"></param>
        /// <param name="ruleModifyRecord"></param>
        /// <returns></returns>
        private GetAuditRuleInfoModel JoinAduitRuleInfoModel(CardVoucherRule rule, AuditRuleRecord auditRecord, RuleAuditModifyRecord ruleModifyRecord)
        {
            GetAuditRuleInfoModel model = new GetAuditRuleInfoModel()
            {
                RuleAfter = RuleHandle.RuleInfoToShow(rule)
            };

            //有审核记录
            if (auditRecord != null)
            {
                model.AuditRecord = Mc.Util.ModelConverter.ConvertObject<AuditRuleRecord, AuditRecordModel>(auditRecord);
                model.AuditRecord.ResultStatusDesc = model.AuditRecord.ResultStatus.Description();
            }

            //有审核对应的更正记录
            if (ruleModifyRecord != null)
            {
                model.IsAdjust = true;
                model.RuleBefore = RuleHandle.RuleInfoToShow(ruleModifyRecord.RuleInfo);
            }

            return model;
        }
        #endregion

        #endregion

        #region 判断指定券模板能否修改
        /// <summary>
        /// 判断指定券模板能否修改
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券模板ID</param>
        /// <returns></returns>
        public async Task<Result> RuleCanEdit(long mallID, long ruleID)
        {
            CardVoucherRule rule = await RuleRep.GetByCVRIDAndMallID(ruleID, mallID);
            ActiveStatus activeStatus = ActiveStatus.None;
            if (rule != null)
            {
                activeStatus = rule.ActiveStatus;
            }

            return RuleCanEdit(activeStatus);
        }

        /// <summary>
        /// 判断指定券模板能否修改
        /// </summary>
        /// <param name="rule">券模板激活状态</param>
        /// <returns></returns>
        public Result RuleCanEdit(ActiveStatus activeStatus)
        {
            if (activeStatus == ActiveStatus.None)
            {
                return new Result() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }

            if (activeStatus == ActiveStatus.Draft || activeStatus == ActiveStatus.Disabled)
            {
                return new Result() { Code = Code.DataError, Message = $"券模板处于 {activeStatus.Description()} 状态，无法修改" };
            }

            return new Result();
        }
        #endregion
    }
}
