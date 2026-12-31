
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 短信服务
    /// </summary>
    public static class SMSService
    {
        public static SMSVCodeRepo smsCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SMSVCodeRepo>();
            }
        }
        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<VerSMSCodeResponse> VerSMSCode(VerSMSCodeRequest request)
        {
            VerSMSCodeResponse res = new VerSMSCodeResponse();

            if (request == null
                || request.MallID <= 0
                || string.IsNullOrWhiteSpace(request.Mobile)
                || string.IsNullOrWhiteSpace(request.VCode))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mobile = request.Mobile.Trim();
            int smsType = (int)request.SMSType;

            DateTime now = DateTime.Now;
            //ios审核专用手机号
            if (request.Mobile == "13564310034" && request.VCode == "9527")
            {
                return res;
            }

            if (await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, mobile, smsType))
            {
                res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                return res;
            }

            var smscode = await smsCodeRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == mobile && t.SMSType == request.SMSType && t.ExpiredTime > now && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.CreateTime, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
            if (smscode == null)
            {
                res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
            }
            else
            {
                if (smscode.VCode == request.VCode)
                {
                    await SmsQuotaCache.Instance.ClearVerifyFailAsync(request.MallID, mobile, smsType);
                }
                else
                {
                    await SmsQuotaCache.Instance.IncrVerifyFailAsync(request.MallID, mobile, smsType);
                    var failLocked = await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, mobile, smsType);

                    if (smscode.CheckNumber >= 5 || failLocked)
                    {
                        await smsCodeRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                        res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                        res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                    }
                    else
                    {
                        await smsCodeRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Inc(t => t.CheckNumber, 1));
                        if (await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, mobile, smsType))
                        {
                            await smsCodeRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                            res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                            res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                        }
                        else
                        {
                            res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                            res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                        }
                    }
                }
            }

            return res;
        }
        /// <summary>
        /// 发送短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<SendSMSCodeResponse> SendSMSCode(SendSMSCodeRequest request)
        {
            SendSMSCodeResponse res = new SendSMSCodeResponse();

            if (request == null
                || request.MallID <= 0
                || string.IsNullOrWhiteSpace(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            string errMsg = "";
            if (!System.Enum.IsDefined(typeof(Mc.ClientUser.Enum.SMSType), request.SMSType.ToString()))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = CodeEnum.Fail.GetDesc();
                return res;
            }

            var mobile = request.Mobile.Trim();
            int smsType = (int)request.SMSType;

            if (await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, mobile, smsType))
            {
                res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                return res;
            }

            Random rad = new Random();//实例化随机数产生器rad；
            int code = rad.Next(1000, 10000);
            string message = "";

            DateTime extime = DateTime.Now.AddSeconds(-60);

            var smshis = await smsCodeRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == mobile && t.SMSType == request.SMSType && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.CreateTime, sortType: SortType.Descending);

            if (smshis != null)
            {
                if (smshis.CreateTime > extime)
                {
                    res.Code = SMSCodeEnum.VCodeSendCooldown.GetValue();
                    res.Message = SMSCodeEnum.VCodeSendCooldown.GetDesc();
                    return res;
                }
            }

            // 决策：短窗 Redis → 日额 Mongo；日额失败/异常必须回滚 win 并 return，避免占窗不发码或继续发码
            if (!await SmsQuotaCache.Instance.TryAcquireSendAsync(request.MallID, mobile))
            {
                res.Code = SMSCodeEnum.VCodeSendTooFrequent.GetValue();
                res.Message = SMSCodeEnum.VCodeSendTooFrequent.GetDesc();
                return res;
            }

            try
            {
                if (!await SmsSendDayQuotaBusiness.TryAcquireAsync(request.MallID, mobile))
                {
                    await SmsQuotaCache.Instance.ReleaseSendAsync(request.MallID, mobile);
                    res.Code = SMSCodeEnum.VCodeSendDailyLimit.GetValue();
                    res.Message = SMSCodeEnum.VCodeSendDailyLimit.GetDesc();
                    return res;
                }
            }
            catch
            {
                await SmsQuotaCache.Instance.ReleaseSendAsync(request.MallID, mobile);
                // 不向外抛堆栈；与 60s 重发限制文案区分
                res.Code = SMSCodeEnum.VCodeSendFailed.GetValue();
                res.Message = SMSCodeEnum.VCodeSendFailed.GetDesc();
                return res;
            }

            if (request.MallID == 10427)
            {
                message = "尊敬的用户，您的验证码是" + code + "，5分钟内有效。为保障账户安全，请勿泄露。";
            }
            else
            {
                message = "尊敬的用户，您的验证码是" + code + "，30分钟内有效。为保障账户安全，请勿泄露。";
            }


            string sendresult = "成功";
            var isok = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
            {
                MallID = request.MallID,
                Message = message,
                Mobile = mobile,
                SmsSendType = SmsHelper.SmsSendType.CheckCode
            });
            if (isok.m != 1)
            {
                res.Code = SMSCodeEnum.SMSServiceErr.GetValue();
                res.Message = SMSCodeEnum.SMSServiceErr.GetDesc();
                sendresult = isok._e;
            }

            await smsCodeRepo.UpdateManyAsync(t => t.MallID == request.MallID && t.Mobile == mobile && t.SMSType == request.SMSType && t.Status == Mall.Enum.Status.Normal, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));

            //记录当前信息入库
            SMSVCode smscode = new SMSVCode() { MallID = request.MallID, Mobile = mobile, Content = message, SendResult = sendresult, VCode = code.ToString(), SMSType = request.SMSType };
            await smsCodeRepo.InsertAsync(smscode);



            return res;
        }
    }
}
