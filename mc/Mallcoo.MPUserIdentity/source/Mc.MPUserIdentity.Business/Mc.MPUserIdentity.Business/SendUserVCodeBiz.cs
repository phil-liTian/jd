using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 短信
    /// </summary>
    public class SendUserVCodeBiz
    {
        SendUserVCodeRepo sendUserCodeRep
        {
            get { return RepositoryContainer.Resolve<SendUserVCodeRepo>(); }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool SendVCodeInsert(SendUserVCode entity)
        {
            return sendUserCodeRep.SendVCodeInsert(entity: entity);
        }
        
        /// <summary>
        /// 验证码数据列表查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public Tuple<List<SendUserVCode>, long> GetList(long mallId, string mobile)
        {
            return sendUserCodeRep.GetList(mallId: mallId, mobile: mobile);
        }

        /// <summary>
        /// 发送验证码
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public Tuple<bool,string> SendVcode(long mallId,string mobile)
        {
            bool isSuess = false;
            string sendResult = "验证码发送成功,请注意查收";
            //发送前判断1分钟只能不能持续发送


            Random rad = new Random();
            int code = rad.Next(1000, 10000);
            string mess = "尊敬的用户，您的验证码是" + code + "，30分钟内有效。为保障账户安全，请勿泄露。";

            DateTime extime = DateTime.Now.AddSeconds(-60);
            var smshis = sendUserCodeRep.Get(t => t.MallID == mallId && t.Mobile == mobile, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
            if (smshis != null && smshis.CreateTime > extime)
            {
                return new Tuple<bool, string>(false, "请60s后再试");
            }
            var isok = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
            {
                MallID = mallId,
                Message = mess,
                Mobile = mobile,
                SmsSendType = SmsHelper.SmsSendType.CheckCode
            });        
            if (isok.m != 1)
            {
                isSuess = false;
                sendResult = isok._e ;
            }
            else {
                isSuess = true;
            }

            SendUserVCode entity = new SendUserVCode();
            entity.Content = mess;
            entity.MallID = mallId;
            entity.Mobile = mobile;
            entity.SendResult = sendResult;
            entity.VCode = code.ToString();
            sendUserCodeRep.Insert(entity);

            return new Tuple<bool, string>(isSuess, sendResult);
        }

        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="vcode">验证码</param>
        /// <returns></returns>
        public Tuple<bool, string> VerSMSCode(long mallId, string mobile,string vcode)
        {
            bool isSuccess = true;
            string mess = "成功";
            DateTime now = DateTime.Now;
            var smscode = sendUserCodeRep.Get(t => t.MallID == mallId && t.Mobile == mobile && t.VCode == vcode && t.ExpiredTime > now, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
            if (smscode == null)
            {
                isSuccess = false;
                mess = "验证码不存在或已失效";
            }
            return new Tuple<bool, string>(isSuccess, mess);
        }


    }
}
