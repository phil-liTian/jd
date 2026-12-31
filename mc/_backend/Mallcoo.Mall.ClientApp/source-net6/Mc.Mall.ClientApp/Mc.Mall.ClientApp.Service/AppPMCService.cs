using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Mc.Util;

namespace Mc.Mall.ClientApp.Service
{
    public class AppPMCService
    {
        private readonly AppPushConsumerService _appPushConsumerService;

        public AppPMCService(AppPushConsumerService appPushConsumerService)
        {
            this._appPushConsumerService = appPushConsumerService;
        }

        ///// <summary>
        ///// App 推送消息消费者信息
        ///// </summary>
        //private AppPushMsgConsumerRepo appPmcRepo
        //{
        //    get
        //    {
        //        return MongoDB.Repository.RepositoryContainer.Resolve<AppPushMsgConsumerRepo>();
        //    }
        //}

        /// <summary>
        /// 用户查询(新增或修改)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<AppPushMsgConsumerRModel> CheckData(AppPushMsgConsumerModel request, long uid)
        {
            #region 2016/10/14 明浩注释
            //AppPushMsgConsumerRModel result = new AppPushMsgConsumerRModel();
            //if (request==null || string.IsNullOrEmpty(request.UUId) || request.MallId==0 || request.AppId==0 || string.IsNullOrEmpty(request.IMEI) || string.IsNullOrEmpty(request.DeviceToken) || request.PushMsgProviderType==0 || request.OSType==0)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}
            //bool isExists=await appPmcRepo.IsExists(mallid: request.MallId, appid: request.AppId, imei: request.IMEI);
            //var entity = DataTransf(request: request, uid: uid);
            //if (isExists)
            //{
            //    //修改
            //   bool isModify= await appPmcRepo.Modify(entity: entity);
            //   if(!isModify)
            //    {
            //        result.Code = CodeEnum.Fail.GetValue();
            //        result.Message = "修改失败";
            //    }else
            //    {
            //        result.Data = true;
            //    }
            //}
            //else
            //{
            //    //新
            //    await appPmcRepo.APMCInsert(entity: entity);
            //    result.Data = true;
            //}
            //return result;
            #endregion 2016/10/14 明浩注释

            AppPushMsgConsumerRModel result = new AppPushMsgConsumerRModel();
            string errMsg;
            var consumer = DataTransf(request, uid);
            if (!AppPushConsumerRequest.ValidateConsumer(consumer, out errMsg))
            {
                result.Code = -1;
                result.Message = errMsg;
                return result;
                //return new AppPushMsgConsumerRModel {Code=-1,Data=false,Message = errMsg};
            }
            var response = await _appPushConsumerService.InsertOrUpdateConsumer(consumer);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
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
            var model = new AppPushMessageModel
            {
                MallId = request.MallId,
                UserId = uid,
            };
            var response = await _appPushConsumerService.GetUnReadCount(model);
            if(response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Data;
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

            var model = new MessageListModel
            {
                PageIndex = request.PageIndex,
                IsPaging = request.IsPaging,
                MallId = request.MallId,
                PageSize = request.PageSize,
                UserId = uid,
            };
            var response = await _appPushConsumerService.GetMessages(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = ModelConverter.ConvertObject<MessageHistoryPage, MessageHistoryPageModel>(response.Data);
            return result;
            //return new ResponseModel<MessageHistoryPage> { Code = response.Code, Message = response.Des, Data = response.Data };
        }

        public async Task<GetDataIsTrueResponse> ReadMessage(MessageReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            var model = new MessageReadModel
            {
                MallId = request.MallId,
                UserId = uid,
                MessageId = request.MessageId,
            };
            var response = await _appPushConsumerService.ReadMessage(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }

        public async Task<GetDataIsTrueResponse> ClearUnReadMsg(MessageRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            var model = new AppPushMessageModel
            {
                MallId = request.MallId,
                UserId = uid,
            };
            var response = await _appPushConsumerService.ClearUnReadMsg(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> RemoveMsg(MessageReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            var model = new MessageReadModel
            {
                MessageId = request.MessageId,
                MallId=request.MallId,
                UserId=uid
               
            };
            var response = await _appPushConsumerService.RemoveMsg(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> RemoveMsgs(BatchMsgReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            var model = new MessagesRemoveRangeModel
            {
                MessageIds = request.MsgIds,
                MallId = request.MallId,
                UserId = uid
            };
            var response = await _appPushConsumerService.RemoveMsgs(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
            return result;
            //return new ResponseModel<bool> { Code = response.Code, Message = response.Des, Data = response.Success };
        }
        public async Task<GetDataIsTrueResponse> ReadMsgs(BatchMsgReadRequest request, long uid)
        {
            GetDataIsTrueResponse result = new GetDataIsTrueResponse();
            var model = new MessagesRemoveRangeModel
            {
                MessageIds = request.MsgIds,
                MallId = request.MallId,
                UserId = uid
            };
            var response = await _appPushConsumerService.ReadMessages(model);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Des;
                return result;
            }
            result.Data = response.Success;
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
        }

    }
}
