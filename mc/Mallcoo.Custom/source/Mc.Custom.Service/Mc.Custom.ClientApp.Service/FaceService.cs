using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository.Face;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Face;
using Mc.Custom.Entity.Face;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class FaceService
    {
        /// <summary>
        /// 消息队列-绑定人脸与用户关系事件 扩展配置Key，
        /// 数据结构：微信模板ID | List<KeyValyePar<券投放ID，券名>>
        /// </summary>
        private const string MQFaceBinduserFaceExConfigKey = "MQFaceBinduserFace_CouponIDs";

        public static FaceBinduserFaceSendCouponRecordRepo faceBinduserFaceSendCouponRecordRepo => RepositoryContainer.Resolve<FaceBinduserFaceSendCouponRecordRepo>();
        /// <summary>
        /// 消息订阅 - 绑定人脸与用户关系事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> MQFaceBinduserFace(MQFaceBinduserFaceRequest request)
        {

            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = MQFaceBinduserFaceExConfigKey,
            });
            if (configRes.Code != 1)
            {
                return new ResponseModel<string>()
                {
                    Code = configRes.Code,
                    Message = "未配置发券信息",
                };
            }
            var exConfigValues = configRes.Data.ConfigValue.Split('|');

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UserID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<string>
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            var user = userRes.Data;

            var wxUserRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID
            });
            var wxOpenID = "";
            if (wxUserRes.Code == 1)
            {
                wxOpenID = wxUserRes.Data.Openid;
            }

            //判断是否已经发券
            if (await faceBinduserFaceSendCouponRecordRepo.Exists(request.MallID, request.UserID))
            {
                return new ResponseModel<string>
                {
                    Code = 2,
                    Message = "存在发券记录，不重复发"
                };
            }

            var coupons = JsonConvert.DeserializeObject<List<KeyValuePair<long, string>>>(exConfigValues[1]);
            Random random = new Random();
            bool isContinueSend = true;

            var sendCouponParam = new SendCouponParam()
            {
                MallID = request.MallID,
                UserList = new List<SendCoupon_UserInfo>()
                {
                    new SendCoupon_UserInfo(){
                        UserID = request.UserID,
                        TraceID = request.Header.TraceID,
                    }
                },
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MPSendCoupon,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Other,
                IsAllSuccess = true,
                SendType = CouponCenter.Enum.OperationMethod.Mall,
                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
            };

            var result = new ResponseModel<string>();
            FaceBinduserFaceSendCouponRecord faceBinduserFaceSendCouponRecord = new FaceBinduserFaceSendCouponRecord()
            {
                MallID = request.MallID,
                UID = request.UserID,
                Mobile = request.Mobile,
            };
            int randomId = 0;
            while (coupons.Count > 0 && isContinueSend)
            {
                randomId = random.Next(0, coupons.Count);
                sendCouponParam.UserList[0].PICMID = coupons[randomId].Key;
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendCouponParam);
                switch (sendRes.Code)
                {
                    case Mc.Coupon.API.ClientCode.APIClientCode.Success:
                        isContinueSend = false;
                        faceBinduserFaceSendCouponRecord.CouponPICMID = coupons[randomId].Key;
                        faceBinduserFaceSendCouponRecord.CouponName = coupons[randomId].Value;
                        faceBinduserFaceSendCouponRecord.IsSendCoupon = true;
                        break;
                    case Mc.Coupon.API.ClientCode.APIClientCode.StockNotEnough:
                        coupons.Remove(coupons[randomId]);
                        break;
                    default:
                        coupons.Remove(coupons[randomId]);
                        break;
                }
            }
            if (coupons.Count == 0)
            {
                result.Code = 0;
                result.Message = "所有券都发放失败";
            }
            //记录发券信息
            await AddFaceBinduserFaceSendCouponRecord(faceBinduserFaceSendCouponRecord);
            //发送短信及微信模板消息
            if (faceBinduserFaceSendCouponRecord.IsSendCoupon == true)
            {
                var sendRes = await SendSMSAndWXTemplateMessage(request.MallID, request.UserID, request.Mobile, wxOpenID, coupons[randomId].Value, exConfigValues[0]);
                await SetFaceBinduserFaceSendCouponRecordRemark(faceBinduserFaceSendCouponRecord.ID, sendRes);
            }
            return result;
        }


        public static async Task AddFaceBinduserFaceSendCouponRecord(FaceBinduserFaceSendCouponRecord entity)
        {
            await faceBinduserFaceSendCouponRecordRepo.AddAsync(entity);
        }

        public static async Task SetFaceBinduserFaceSendCouponRecordRemark(long id, string remark)
        {
            await faceBinduserFaceSendCouponRecordRepo.UpdateOneAsync(o => o.ID == id, o => o.Set(p => p.Remark, remark));
        }

        public static async Task<string> SendSMSAndWXTemplateMessage(long mallId, long uid, string mobile, string wxOpenId, string couponName, string wxTemplateId)
        {
            //有微信openid就发微信模板消息否则发短信
            if (string.IsNullOrWhiteSpace(wxOpenId))
            {
                var res = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                {
                    MallId = Convert.ToInt32(mallId),
                    Mobile = mobile,
                    BusinessModuleId = "CustomSMS",
                    BusinessNodeId = "FaceBinduserFaceSendCoupon",
                    Parameters = new Dictionary<string, string>()
                    {
                        { "CouponName",couponName}
                    }
                });
                return "已发送短信";
            }
            else
            {
                var now = DateTime.Now;
                var opServiceRes = await Mc.OPService.Client.APIClient.GetInstance.SendTemplateMessageAsync(new OPService.ContractModel.SendTemplateMessageRequest()
                {
                    MallID = mallId,
                    OpenID = wxOpenId,
                    templateID = wxTemplateId,
                    data = $"{{\"first\":{{\"value\":\"尊敬的客户，恭喜您获得1张礼券。\"}},\"keyword1\":{{\"value\":\"无\"}},\"keyword2\":{{\"value\":\"{now.Year}年{now.Month}月{now.Day}日 {now.ToString("HH:mm")}\"}},\"remark\":{{\"value\":\"数量有限，抢完为止。快去“我的券包”看看吧~\"}}}}",
                    PlatForm = OPService.Enum.PlatForm.WeiXin,
                    dataFormat = 1,
                    url = "https://m.mallcoo.cn/a/coupon/10029",
                });
                return "已推送微信模板消息";
            }
        }
    }
}
