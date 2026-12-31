using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Mc.MessageCenter.Client;
//using Mc.MessageCenter.Protocol;
using Mc.Util;
//using Mc.MessageCenter.Protocol.Std;
//using Mc.MessageCenter.Client.Std;
using Raven.Rpc.HttpProtocol;

namespace Mc.Mall.ClientApp.Service
{
    public class AppPMCService
    {
        /*private readonly AppPushConsumerService _appPushConsumerService;

        public AppPMCService()
        {
            this._appPushConsumerService = new AppPushConsumerService(new RpcHttpClient(""));
        }

        public async Task<AppPushMsgConsumerRModel> CheckData(AppPushMsgConsumerModel request, long uid)
        {
            AppPushMsgConsumerRModel result = new AppPushMsgConsumerRModel();
            string errMsg;
            //var consumer = DataTransf(request, uid);
            //if (!AppPushConsumerRequest.ValidateConsumer(consumer, out errMsg))
            //{
            //    result.Code = -1;
            //    result.Message = errMsg;
            //    return result;
            //    //return new AppPushMsgConsumerRModel {Code=-1,Data=false,Message = errMsg};
            //}
            //var response = await MessageCenter.Client.AppPushConsumerService.Instance.InsertOrUpdateConsumer(consumer);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;

            //return new AppPushMsgConsumerRModel {Code = response.Code,Message = response.Des,Data=response.Success};
        }
        /// <summary>
        /// 获取用户APP消息未读条数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetCountResponse> GetCount(MessageRequest request, long uid)
        {
            GetCountResponse result = new GetCountResponse();
            //var model = new AppPushMessageModel
            //{
            //    MallId = request.MallId,
            //    UserId = uid,
            //};
            //var response = await Mc.MessageCenter.Client.AppPushConsumerService.Instance.GetUnReadCount(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Data;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<int> { Code = response.Code, Message = response.Des, Data = response.Data };
        }

        /// <summary>
        /// 弃用！！！
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetMessageHistoryPageResponse> GetMessages(MessageListRequest request, long uid)
        {
            GetMessageHistoryPageResponse result = new GetMessageHistoryPageResponse();
            result.Data = new MessageHistoryPageModel();

            //var model = new MessageListModel
            //{
            //    PageIndex = request.PageIndex,
            //    IsPaging = request.IsPaging,
            //    MallId = request.MallId,
            //    PageSize = request.PageSize,
            //    UserId = uid,
            //};
            //var response = await AppPushConsumerService.Instance.GetMessages(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = ModelConverter.ConvertObject<MessageHistoryPage, MessageHistoryPageModel>(response.Data);
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<MessageHistoryPage> { Code = response.Code, Message = response.Des, Data = response.Data };
        }

        public async Task<GetDataIsTrueResponse> ReadMessage(MessageReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            //var model = new MessageReadModel
            //{
            //    MallId = request.MallId,
            //    UserId = uid,
            //    MessageId = request.MessageId,
            //};
            //var response = await AppPushConsumerService.Instance.ReadMessage(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }

        public async Task<GetDataIsTrueResponse> ClearUnReadMsg(MessageRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            //var model = new AppPushMessageModel
            //{
            //    MallId = request.MallId,
            //    UserId = uid,
            //};
            //var response = await AppPushConsumerService.Instance.ClearUnReadMsg(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> RemoveMsg(MessageReadRequest request)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            //var model = new MessageReadModel
            //{
            //    MessageId = request.MessageId
            //};
            //var response = await AppPushConsumerService.Instance.RemoveMsg(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> RemoveMsgs(BatchMsgReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            //var model = new MessagesRemoveRangeModel
            //{
            //    MessageIds = request.MsgIds,
            //    MallId = request.MallId,
            //    UserId = uid
            //};
            //var response = await AppPushConsumerService.Instance.RemoveMsgs(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> ReadMsgs(BatchMsgReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            //var model = new MessagesRemoveRangeModel
            //{
            //    MessageIds = request.MsgIds,
            //    MallId = request.MallId,
            //    UserId = uid
            //};
            //var response = await AppPushConsumerService.Instance.ReadMessages(model);
            //if (response.Code != CodeEnum.Success.GetValue())
            //{
            //    result.Code = response.Code;
            //    result.Message = response.Des;
            //    return result;
            //}
            //result.Data = response.Success;
            //return result;
            result.Code = -1;
            result.Message = "Service_MessageCenter已弃用";
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private AppPushConsumerRequest DataTransf(AppPushMsgConsumerModel request, long uid)
        {
            return new AppPushConsumerRequest()
            {
                UUId = request.UUId,
                ProjectConfigId = request.ProjectConfigId,
                UserId = uid,
                AppInfoId = request.AppInfoId,
                IMEI = request.IMEI,
                DeviceToken = request.DeviceToken,
                OSType = (MobileOSType)request.OSType,
                MallID = request.MallID,
                CertType = request.CertType,
            };
        }*/

    }
}
