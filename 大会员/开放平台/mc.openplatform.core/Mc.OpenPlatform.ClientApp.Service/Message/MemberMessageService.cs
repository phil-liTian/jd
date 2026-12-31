using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Message
{
    /// <summary>
    /// 推送消息服务
    /// </summary>
    public class MemberMessageService
    {
        /// <summary>
        /// 会员等级变更 单日100
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ChangeGrade(long mallID, ChangeGradeParam param)
        {
            if (mallID <= 0 || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo))
                || string.IsNullOrEmpty(param.CurrentGrade) || string.IsNullOrEmpty(param.OriginalGrade) || param.ChangeTime == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = mallID,
            });
            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            #region 消息中心推送2.0
            try
            {
                //推送消息
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", HttpUtility.UrlDecode(param.CurrentGrade));
                parameters.Add("originalCard", HttpUtility.UrlDecode(param.OriginalGrade));
                parameters.Add("changeTime", param.ChangeTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "gradechange",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion

            var result = ResponseBuilder.Create(ClientCode.Success);
            return result;

        }


        #region 会员卡升降级提醒 单日10
        /// <summary>
        /// 升级进度提醒 单日10
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> UpGrade(long mallID, GradeUpParam param)
        {
            if (mallID <= 0 ||
                (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)) ||
                string.IsNullOrEmpty(param.CurrentGrade) ||
                string.IsNullOrEmpty(param.TargetGrade) ||
                string.IsNullOrWhiteSpace(param.Desc) ||
                string.IsNullOrWhiteSpace(param.ConditionValue) ||
                string.IsNullOrWhiteSpace(param.CurrentValue))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = mallID,
            });
            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            #region 消息中心推送2.0
            try
            {
                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", HttpUtility.UrlDecode(param.CurrentGrade));
                parameters.Add("targetCard", HttpUtility.UrlDecode(param.TargetGrade));
                parameters.Add("curvalue", HttpUtility.UrlDecode(param.CurrentValue));
                parameters.Add("condition", HttpUtility.UrlDecode(param.ConditionValue));
                parameters.Add("desc", HttpUtility.UrlDecode(param.Desc));
                parameters.Add("curDesc", HttpUtility.UrlDecode(param.CurrentValueDesc));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "upgrade",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };
                //消息发送时间处理
                if (param.SendTime.HasValue && param.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = param.SendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion
            var result = ResponseBuilder.Create(ClientCode.Success);
            return result;

        }
        /// <summary>
        /// 降级进度提醒 单日3000
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> DownGrade(long mallID, GradeDownParam param)
        {
            if (mallID <= 0 ||
                (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)) ||
                string.IsNullOrEmpty(param.CurrentGrade) ||
                string.IsNullOrEmpty(param.TargetGrade) ||
                param.GradeDownTime == DateTime.MinValue ||
                string.IsNullOrWhiteSpace(param.Desc) ||
                string.IsNullOrWhiteSpace(param.ConditionValue) ||
                string.IsNullOrWhiteSpace(param.CurrentValue))
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                Mobile = param.Mobile,
                CardNO = param.MallCardNo,
                MallID = mallID,
            });
            if (mallCardResponse.Code != (int)ClientCode.Success || mallCardResponse.Data == null)
                return ResponseBuilder.Create(ClientCode.NotMember);

            #region 消息中心推送2.0
            try
            {
                //消息推送参数
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("curCard", HttpUtility.UrlDecode(param.CurrentGrade));
                parameters.Add("targetCard", HttpUtility.UrlDecode(param.TargetGrade));
                parameters.Add("curvalue", HttpUtility.UrlDecode(param.CurrentValue));
                parameters.Add("condition", HttpUtility.UrlDecode(param.ConditionValue));
                parameters.Add("desc", HttpUtility.UrlDecode(param.Desc));
                parameters.Add("downtime", param.GradeDownTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                {
                    Module = "member",
                    Event = "downgrade",
                    MallId = mallID,
                    Parameters = parameters,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCardResponse.Data.UID }
                };
                //消息发送时间处理
                if (param.SendTime.HasValue && param.SendTime.Value.AddMinutes(1) > DateTime.Now)
                {
                    msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = param.SendTime.Value };
                }
                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgRequest);
            }
            catch (Exception ex)
            {

            }
            #endregion
            var result = ResponseBuilder.Create(ClientCode.Success);
            return result;

        }
        #endregion

    }
}
