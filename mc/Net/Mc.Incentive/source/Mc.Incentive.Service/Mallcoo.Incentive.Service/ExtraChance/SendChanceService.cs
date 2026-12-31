using Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance;
using Mc.Incentive.Service.Repository.Record;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using Mc.Incentive.Enum.Record;
using Mc.Incentive.Service.Repository.Rule;

namespace Mc.Incentive.Service.ExtraChance
{
    /// <summary>
    /// 操作用户额外参与机会Service
    /// </summary>
    public class SendChanceService
    {
        #region GetInstance
        private static Lazy<SendChanceService> _lazy = new Lazy<SendChanceService>(() => { return new SendChanceService(); });
        public static SendChanceService GetInstance => _lazy.Value;
        private SendChanceService() { }
        #endregion

        #region Init

        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync ExtraChanceInfoRepAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// 满赠基础规则表 异步仓储实例
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync IBRRepAsync => RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();
        #endregion

        #region 发放用户额外参与机会【单次】【多次】

        #region 单次发放用户额外参与机会
        /// <summary>
        /// 单次发放用户额外参与机会
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<SendChanceResponse> SendChance(SendChanceRequest request)
        {
            SendChanceResponse response = new SendChanceResponse();

            #region 基础参数校验
            if (request == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            #region 调用批量发放用户额外参与机会（只不过是单次）
            SendChanceBatchResponse batchResponse = await SendChanceBatch(request.Channel, new List<SendChanceEntity>() { request.SendChance });
            #endregion

            #region 拼接结果集
            response.Code = batchResponse.Code;
            response.Message = batchResponse.Message;
            response.Data = batchResponse.Data != null ? batchResponse.Data.FirstOrDefault() : null;
            #endregion

            return response;
        }
        #endregion

        #region 批量发放用户额外参与机会
        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<SendChanceBatchResponse> SendChanceBatch(SendChanceBatchRequest request)
        {
            SendChanceBatchResponse response = new SendChanceBatchResponse();

            #region 基础参数校验
            if (request == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            return await SendChanceBatch(request.Channel, request.SendChanceList);
        }
        #endregion

        #region 批量发放用户额外参与机会
        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        /// <param name="channel">发放渠道类别</param>
        /// <param name="sendChanceList">发放参与机会信息集合</param>
        /// <returns></returns>
        private async Task<SendChanceBatchResponse> SendChanceBatch(ChannelType channel, List<SendChanceEntity> sendChanceList)
        {
            SendChanceBatchResponse response = new SendChanceBatchResponse();

            #region 基础参数校验
            if (channel <= 0 || sendChanceList == null || sendChanceList.Count == 0)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            foreach (var sendChance in sendChanceList)
            {
                if (sendChance.IsNonGroupAndMall() || sendChance.IBRID <= 0 || sendChance.UserID <= 0 || sendChance.JoinLimitCount <= 0
                    || string.IsNullOrWhiteSpace(sendChance.ChannelTraceID) || sendChance.EnableBeginTime <= DateTime.MinValue
                    || sendChance.EnableEndTime >= DateTime.MaxValue)
                {
                    response.Code = ServiceCode.ParamsError;
                    response.Message = response.Code.Desc();
                    return response;
                }
            }
            #endregion

            #region 获取其对应的满赠基础规则支持能力信息
            IEnumerable<long> ibrIDs = sendChanceList.Select(x => x.IBRID);
            List<IncentiveBaseRule> ibrList = await IBRRepAsync.GetSpecialByIDs(ibrIDs);
            #endregion

            response.Data = new List<SendChanceModel>();
            #region 循环发送用户额外参与机会
            foreach (var sendChance in sendChanceList)
            {
                #region 对应满赠规则校验

                IncentiveBaseRule ibr = sendChance.IsGroup()
                    ? ibrList.FirstOrDefault(x => x.ID == sendChance.IBRID && x.GroupID == sendChance.GroupID && x.LevelType == LevelType.Group)
                    : ibrList.FirstOrDefault(x => x.ID == sendChance.IBRID && x.MallID == sendChance.MallID && x.LevelType == LevelType.Mall);
                if (ibr == null)
                {
                    response.Data.Add(GetSendChanceModel(sendChance, ServiceCode.DataError, string.Format("未匹配到对应规则信息（规则ID：{0}）", sendChance.IBRID)));
                    continue;
                }
                if (!ibr.IsExtraChance)
                {
                    response.Data.Add(GetSendChanceModel(sendChance, ServiceCode.DataError, string.Format("规则不支持额外参与机会，禁止向其发放机会（规则ID：{0}）", sendChance.IBRID)));
                    continue;
                }
                #endregion

                //拼接实体
                ExtraChanceInfo entity = GetExtraChanceInfo(sendChance, channel);

                //重复提交数据校验
                ExtraChanceInfo checkSendEntity = await ExtraChanceInfoRepAsync.CheckSend(entity.TraceID);
                if (checkSendEntity != null)
                {
                    response.Data.Add(GetSendChanceModel(sendChance, ServiceCode.RepeatSubmit));
                    continue;
                }

                //发放用户额外参与机会
                bool sendResult = await ExtraChanceInfoRepAsync.SendChance(entity);
                ServiceCode sendCode = sendResult ? ServiceCode.Success : ServiceCode.Fail;
                string sendCodeMsg = sendResult ? null : "发放失败，可能是触发唯一索引导致";
                response.Data.Add(GetSendChanceModel(sendChance, sendCode, sendCodeMsg));
            }
            #endregion

            return response;
        }
        #endregion

        #region 组装发放用户额外参与机会接口返回的结果集
        /// <summary>
        /// 组装发放用户额外参与机会接口返回的结果集
        /// </summary>
        /// <param name="sendChance">发放额外参与机会Entity</param>
        /// <param name="code">发放结果Code</param>
        /// <param name="codeMsg">发放结果Code描述</param>
        /// <returns></returns>
        private SendChanceModel GetSendChanceModel(SendChanceEntity sendChance, ServiceCode code, string codeMsg = null)
        {
            SendChanceModel sendChanceModel = new SendChanceModel()
            {
                MallID = sendChance.MallID,
                ChannelTraceID = sendChance.ChannelTraceID,
                Success = (code == ServiceCode.Success || code == ServiceCode.RepeatSubmit) ? true : false,
                Code = code,
            };
            sendChanceModel.CodeMsg = codeMsg != null ? codeMsg : sendChanceModel.Code.Desc();

            return sendChanceModel;
        }
        #endregion

        #region 发放赠品接口组装用户额外参与机会实体
        /// <summary>
        /// 发放赠品接口组装用户额外参与机会实体
        /// </summary>
        /// <param name="sendChance">发放额外参与机会Entity</param>
        /// <param name="channel">发放渠道</param>
        /// <returns></returns>
        private ExtraChanceInfo GetExtraChanceInfo(SendChanceEntity sendChance, ChannelType channel)
        {
            ExtraChanceInfo entity = new ExtraChanceInfo()
            {
                GroupID = sendChance.GroupID,
                MallID = sendChance.MallID,
                Channel = channel,
                ChannelTraceID = sendChance.ChannelTraceID,
                //全表唯一追踪ID
                TraceID = string.Format("{0}_{1}", sendChance.ChannelTraceID, (int)channel),
                IBRID = sendChance.IBRID,
                IARID = sendChance.IARID.HasValue ? sendChance.IARID.Value : 0,
                UserID = sendChance.UserID,
                Mobile = sendChance.Mobile,
                EnableBeginTime = sendChance.EnableBeginTime,
                EnableEndTime = sendChance.EnableEndTime,
                State = Enum.StateType.Normal,
            };
            entity.JoinLimitCount = entity.StoreOverJoinLimitCount = sendChance.JoinLimitCount;
            entity.CreateTime = entity.UpdateTime = DateTime.Now;

            return entity;
        }
        #endregion

        #endregion
    }
}
