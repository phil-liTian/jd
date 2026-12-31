using MallCoo.Framework.MongoDB;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.SMS
{
    /// <summary>
    /// 短信服务
    /// </summary>
    public class SMSService
    {
        private SMSVCodeRepositoryAsync repository => RepositoryContainer.Resolve<SMSVCodeRepositoryAsync>();


        /// <summary>
        /// 获取验证码 单日300次
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<APIResponse<long>> SendVCode(string appID, string publicKey, long mallID, string mobile, SMSType smsType,long expiredTime = 30)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<long>(ClientCode.ParamsError);

            try
            {
                DateTime now = DateTime.Now;
                DateTime extime = now.AddSeconds(-60);
                var smsvCode = await repository.GetAsync(x => x.AppID == appID && x.MallID == mallID && x.Mobile == mobile && x.SMSType == smsType, null, x => x.CreateTime, SortType.Descending);
                if (smsvCode != null && smsvCode.CreateTime > extime)
                    return ResponseBuilder.Create<long>(ClientCode.TryAgainLater);

                Random ran = new Random();
                string code = ran.Next(100000, 1000000).ToString();
                var smsSendRes = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms
                {
                    MallID = mallID,
                    Mobile = mobile,
                    SmsSendType = SmsHelper.SmsSendType.CheckCode,
                    Message = $"尊敬的用户，您的验证码是{code}，{expiredTime}分钟内有效。为保障账户安全，请勿泄露。",
                });
                if (smsSendRes.m != (int)ClientCode.Success)
                    return ResponseBuilder.Create<long>(ClientCode.Fail);

                var model = new SMSVCode();
                model.AppID = appID;
                model.PublicKey = publicKey;
                model.MallID = mallID;
                model.Mobile = mobile;
                model.SMSType = smsType;
                model.CreateTime = now;
                model.ExpiredTime = now.AddMinutes(expiredTime);
                model.VCode = code;
                model.ID = appID + mobile + code + (int)smsType;
                await repository.InsertAsync(model);

                var result = ResponseBuilder.Create<long>(ClientCode.Success);
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<long>(ClientCode.Error);
            }
        }


        /// <summary>
        /// 发送短消息 单日300次
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<APIResponse> SendMsg(CheckAPIAuthority basicInfo, string mobile, string content)
        {
            if (basicInfo.MallID <= 0)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            try
            {
                var smsSendRes = await Task.Run(()=>SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms
                {
                    MallID = basicInfo.MallID,
                    SmsSendType = SmsHelper.SmsSendType.Content,
                    Mobile = mobile,
                    Message = content,
                }));

                if (smsSendRes.m != (int)ClientCode.Success)
                    return ResponseBuilder.Create(ClientCode.Fail);

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

    }
}
