using Mc.Coupon.API.ClientCode;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WeBank;
using Mc.Custom.ClientApp.Service.MQ;
using Mc.Custom.Entity.WeBank;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 微众银行消息发布
    /// </summary>
    public class WeBankService
    {
        private static MLong_CustomRepostory<WeBankRegisterNotify> notifyRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<WeBankRegisterNotify>>();

        private static MLong_CustomRepostory<EncryptFile> encryptFileRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<EncryptFile>>();

        private static MallExtentionConfigRepo mallExtentionConfigRepo => RepositoryContainer.Resolve<MallExtentionConfigRepo>();


        /// <summary>
        /// 消息发布
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> Publish(RegisterNotifyRequest request)
        {
            try
            {
                // 10201_view_2245432
                if (string.IsNullOrEmpty(request.UserId))
                {
                    return new ContractModel.ResponseModel
                    {
                        Code = 0,
                        Message = "用户信息有误-" + request.UserId
                    };
                }
                var splits = request.UserId.Split('_');
                if (splits.Length != 3)
                {
                    return new ContractModel.ResponseModel
                    {
                        Code = 0,
                        Message = "用户信息有误-" + request.UserId
                    };
                }
                var notify = new WeBankRegisterNotify
                {
                    MallID = Convert.ToInt64(splits[0]),
                    NotifyTime = DateTime.Now,
                    PublishStatus = Enum.MQ.PublishStatus.UnPublish,
                    PublishTime = DateTime.Now,
                    UID = Convert.ToInt64(splits[2]),
                    UserType = splits[1] == "view" ? Enum.UserType.ViewUser : Enum.UserType.MPUser
                };
                if (await notifyRepository.ExistsAsync(e => e.UID == notify.UID && e.MallID == notify.MallID && e.PublishStatus == Enum.MQ.PublishStatus.Published))
                {
                    return new ContractModel.ResponseModel { };
                }

                var message = new
                {
                    MallID = notify.MallID,
                    UID = notify.UID,
                    UserType = (int)notify.UserType,
                    UserTypeName = notify.UserType.GetDesc(),
                    PublishTime = DateTime.Now
                };
                var result = CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                    CustomRabbitClient.WEBANKREGISTERPUBLISHROUTEKEY, CustomRabbitClient.EXCHANGE);
                notify.PublishTime = DateTime.Now;
                notify.PublishStatus = result ? Enum.MQ.PublishStatus.Published : Enum.MQ.PublishStatus.Failed;
                await notifyRepository.FindOneAndUpdateAsync(e => e.UID == notify.UID && e.MallID == notify.MallID, notify, true);
                return new ContractModel.ResponseModel { };
            }
            catch (Exception ex)
            {
                return new ContractModel.ResponseModel
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 微众银行用户同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> WeBankUserSync(WeBankUserSyncRequest request)
        {
            if(string.IsNullOrEmpty(request.UserID))
            {
                return new ResponseModel<string> { 
                    Code = 0,
                    Message = "页面参数配置有误!"
                };
            }
            var urlConfig = await mallExtentionConfigRepo.GetAsync(e => e.MallID == request.MallID && e.ConfigKey == "WeBankRegisterRelateUrl" && e.Status == Mall.Enum.Status.Normal);
            if (urlConfig == null || string.IsNullOrEmpty(urlConfig.ConfigValue))
            {
                return new ResponseModel<string>
                {
                    Code = 0,
                    Message = "跳转小程序页面地址配置有误!"
                };
            }
            var syncRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "WeBankUserSync",
                Args = new List<string> { request.UserID }
            })).ConfigureAwait(false);

            if (syncRes.Data.IsSuccess|| syncRes.Data.Response.Contains("14190002"))
            {
                return new ResponseModel<string> { Data = urlConfig.ConfigValue };
            }
            if (string.IsNullOrEmpty(syncRes.Message))
            {
                syncRes.Message = syncRes.Data?.ExceptionMessage;
            }
            return new ResponseModel<string>
            {
                Code = 0,
                Message = syncRes.Message
            };
        }

        /// <summary>
        /// 文件上传通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UploadNotify(UploadNotifyRequest request)
        {
            if (request.Files != null && request.Files.Count > 0)
            {
                var mallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest {
                        MallIDList = request.Files.Select(e=>e.MallID).ToList()
                });
                if(mallList.Code!=1|| mallList.Data.Count == 0)
                {
                    return new ResponseModel { 
                        Code = 0,
                        Message = "商场不存在"
                    };
                }
                foreach(var file in request.Files)
                {
                    var en_file = new EncryptFile { 
                        FilePath = file.Path,
                        MallID = file.MallID,
                        NotifyTime = DateTime.Now,
                        TransID = request.TransID,
                        MallName = mallList.Data.FirstOrDefault(e => e.MallID == file.MallID)?.MallName
                    };
                    await encryptFileRepository.FindOneAndUpdateAsync(e => e.MallID == en_file.MallID 
                        && e.TransID == en_file.TransID, en_file, true);
                }
            }
            return new ResponseModel { };
        }
    }
}
