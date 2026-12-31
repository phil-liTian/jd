using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Service.Repository;
using Mc.MemberPro.Service.Repository.Privilege;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Privilege
{
    /// <summary>
    /// 权益发放记录Service
    /// </summary>
    public class PrivilegeRecordService
    {

        #region 初始化
        /// <summary>
        /// 权益发放记录 - 异步仓储
        /// </summary>
        private readonly PrivilegeRecordRepositoryAsync PrivilegeRecordRepAsync;
        /// <summary>
        /// 会员权益 - 异步仓储
        /// </summary>
        private readonly MemberPlusPrivilegeRepositoryAsync MemberPlusPrivilegeRepAsync;
        /// <summary>
        /// 订单 - 异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync OrderRepAsync;
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;

        public PrivilegeRecordService(PrivilegeRecordRepositoryAsync privilegeRecordRepositoryAsync, MemberPlusPrivilegeRepositoryAsync memberPlusPrivilegeRepositoryAsync
            , OrderRepositoryAsync orderRepositoryAsync, MemberPlusRepositoryAsync memberPlusRepositoryAsync)
        {
            this.PrivilegeRecordRepAsync = privilegeRecordRepositoryAsync;
            this.MemberPlusPrivilegeRepAsync = memberPlusPrivilegeRepositoryAsync;
            this.OrderRepAsync = orderRepositoryAsync;
            this.MemberPlusRepAsync = memberPlusRepositoryAsync;
        }
        #endregion

        #region 上传权益发放记录
        /// <summary>
        /// 上传权益发放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UploadData(UploadDataRequest request)
        {
            ResponseModel response = new ResponseModel();

            #region 请求参数校验
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || string.IsNullOrWhiteSpace(request.RequestID)
                || (request.PrivilegeID <= 0 && string.IsNullOrWhiteSpace(request.RuleID)) || request.GrantTime <= DateTime.MinValue)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                return response;
            }
            #endregion

            //生成唯一的TraceID（做请求幂等性验证）
            string traceID = string.Format("{0}_{1}", request.RequestID, request.Type.GetValue());

            #region 基本数据获取及检查
            var checkDataResponse = await CheckData(request, traceID);
            if (checkDataResponse.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkDataResponse.Code;
                response.Message = checkDataResponse.Message;
                return response;
            }
            PrivilegeCheckData privilegeCheckData = checkDataResponse.Data;
            #endregion

            //生成营销发放记录实体
            PrivilegeRecord privilegeRecord = GetPrivilegeRecordEntity(request, privilegeCheckData, traceID);

            #region 将营销发放记录实体保存在数据库中（做幂等校验）
            try
            {
                await PrivilegeRecordRepAsync.Add(privilegeRecord);
            }
            catch (Exception)
            {
                #region 重复提交数据验证
                var plrGet = await PrivilegeRecordRepAsync.GetExistByTraceID(traceID);
                if (plrGet != null && plrGet.ID > 0)
                {
                    response.Code = CodeEnum.RepeatSubmit.GetValue();
                }
                else
                {
                    response.Code = CodeEnum.Error.GetValue();
                }
                return response;
                #endregion
            }
            #endregion

            return response;
        }

        #region 上传权益发放记录 的 基本数据获取和检查
        /// <summary>
        /// 上传权益发放记录 的 基本数据获取和检查
        /// </summary>
        /// <param name="request"></param>
        /// <param name="traceID">唯一ID</param>
        /// <returns></returns>
        private async Task<ResponseModel<PrivilegeCheckData>> CheckData(UploadDataRequest request, string traceID)
        {
            ResponseModel<PrivilegeCheckData> response = new ResponseModel<PrivilegeCheckData>();

            #region 重复提交数据验证
            PrivilegeRecord privilegeRecord = await PrivilegeRecordRepAsync.GetExistByTraceID(traceID);
            if (privilegeRecord != null && privilegeRecord.ID > 0)
            {
                response.Code = CodeEnum.RepeatSubmit.GetValue();
                return response;
            }
            #endregion

            #region 获取对应的会员权益并验证对应
            MemberPlusPrivilege memberPlusPrivilege = null;
            if (request.PrivilegeID > 0)
            {
                memberPlusPrivilege = await MemberPlusPrivilegeRepAsync.GetByID(request.MallID, request.PrivilegeID);
            }
            else if (!string.IsNullOrWhiteSpace(request.RuleID))
            {
                memberPlusPrivilege = await MemberPlusPrivilegeRepAsync.GetByRuleID(request.MallID, request.RuleID);
            }
            //必须得有对应的会员权益
            if (memberPlusPrivilege == null)
            {
                response.Code = CodeEnum.MemberPlusPrivilegeIsNull.GetValue();
                return response;
            }
            //会员权益的类别必须得是一致的（比如第三方上传的只能用第三方类别）
            if (memberPlusPrivilege.PrivilegeType != request.Type)
            {
                response.Code = CodeEnum.PrivilegeTypeNotMatching.GetValue();
                return response;
            }
            #endregion

            #region 发放的权益记录必须要处于付费会员周期中
            var orders = await OrderRepAsync.GetUsefulLifeByTime(request.MallID, request.UserID, request.GrantTime);
            if (orders == null || orders.Count<=0)
            {
                response.Code = CodeEnum.PrivilegeRecordNotInTime.GetValue();
                return response;
            }
            //可能在一个区间内存在多个有效order，默认取第一个order
            var order = orders.OrderByDescending(x => x.CreateTime).FirstOrDefault();
            #endregion

            #region 用户付费会员信息获取及验证
            var memberPlus = await MemberPlusRepAsync.GetUseByUID(request.MallID, request.UserID);
            if (memberPlus == null)
            {
                response.Code = CodeEnum.MemberPlusNotFound.GetValue();
                return response;
            }
            #endregion

            #region 拼接返回结果
            response.Data = new PrivilegeCheckData()
            {
                MemberPlusID = memberPlus.ID,
                MemberPlusPrivilegeID = memberPlusPrivilege.ID,
                MemberPlusPrivilegeName = memberPlusPrivilege.Name,
                Name = memberPlusPrivilege.Name,
                OrderID = order.ID,
                CardNo = order.CardNo,
                Mobile = order.Mobile,
                NickName = order.NickName,
                UserID = order.UserID,
                Cost = request.Cost
            };
            #region 权益价值
            if (response.Data.Cost <= 0 || memberPlusPrivilege.AutoMarketingRules != null)
            {
                AutoMarketingRule autoMarketingRule = memberPlusPrivilege.AutoMarketingRules?.FirstOrDefault(x => x.RuleID == request.RuleID);
                if (autoMarketingRule != null)
                {
                    response.Data.Cost = autoMarketingRule.Cost;
                }
            }
            #endregion
            #endregion

            return response;
        }
        #endregion
        #region 生成权益发放记录实体
        /// <summary>
        /// 生成权益发放记录实体
        /// </summary>
        /// <param name="request">上传权益发放记录入参DTO</param>
        /// <param name="privilegeCheckData">对应的权益相关信息实体</param>
        /// <param name="traceID">唯一ID</param>
        /// <returns></returns>
        private PrivilegeRecord GetPrivilegeRecordEntity(UploadDataRequest request, PrivilegeCheckData privilegeCheckData, string traceID)
        {
            PrivilegeRecord privilegeRecord = new PrivilegeRecord()
            {
                RequestID = request.RequestID,
                MallID = request.MallID,
                UserID = request.UserID,
                CardNo = privilegeCheckData.CardNo,
                Mobile = privilegeCheckData.Mobile,
                NickName = privilegeCheckData.NickName,
                RuleID = request.RuleID,
                OrderID = privilegeCheckData.OrderID,
                Cost = privilegeCheckData.Cost,
                GrandTime = request.GrantTime,
                GrantChannel = request.GrantChannel,
                GrantContent = request.GrantContent,
                MemberPlusID = privilegeCheckData.MemberPlusID,
                PrivilegeID = privilegeCheckData.MemberPlusPrivilegeID,
                PrivilegeName = privilegeCheckData.MemberPlusPrivilegeName,
                GrantType = request.GrantType,
                Type = request.Type,
                TraceID = traceID
            };
            //营销资源内容（BI有）
            if (request.ResourceContentList != null && request.ResourceContentList.Count > 0)
            {
                privilegeRecord.ResourceContentList = Mc.Util.ModelConverter.ConvertObject<List<ContractModel.Service.V1.Privilege.ResourceContent>, List<Entity.ResourceContent>>(request.ResourceContentList);
            }

            return privilegeRecord;
        }
        #endregion

        #endregion
    }
}
