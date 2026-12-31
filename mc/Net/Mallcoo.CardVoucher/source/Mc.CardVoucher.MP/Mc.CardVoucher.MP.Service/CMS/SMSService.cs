using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    ///// <summary>
    ///// 短信服务
    ///// </summary>
    //public class SMSService
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 短信验证仓储
    //    /// </summary>
    //    public SMSVCodeRepositoryAsync smsvcRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<SMSVCodeRepositoryAsync>();
    //        }
    //    }

    //    #endregion

    //    #region 验证短信验证码正确性

    //    /// <summary>
    //    /// 验证短信验证码正确性
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="mobile">手机号码</param>
    //    /// <param name="vcode">验证码</param>
    //    /// <param name="smsType">验证码类型</param>
    //    /// <returns></returns>
    //    public async Task<Response> CheckSMSCode(long mallID, string mobile, string vcode, SMSType smsType)
    //    {
    //        Response response = new Response();

    //        if (mallID < 1 || mobile.Length < 11 || string.IsNullOrEmpty(vcode))
    //        {
    //            response.Code = Code.ParameterError;
    //            response.Message = response.Code.Description();
    //            return response;
    //        }

    //        DateTime now = DateTime.Now;
    //        var smscode = await smsvcRepAsync.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.VCode == vcode && t.SMSType == smsType && t.ExpiredTime > now, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
    //        response.Code = Code.Success;
    //        if (smscode == null)
    //        {
    //            response.Code = Code.VCodeIsNullOrExpried;
    //        }
    //        response.Message = response.Code.Description();
    //        return response;
    //    }

    //    #endregion

    //    #region 发送短信验证码

    //    /// <summary>
    //    /// 发送短信验证码
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="mobile">手机号码</param>
    //    /// <param name="smsType">验证码类型</param>
    //    /// <returns></returns>
    //    public async Task<Response> SendSMSCode(long mallID, string mobile, SMSType smsType)
    //    {
    //        Response response = new Response();
    //        if (mallID < 1 || mobile.Length < 11)
    //        {
    //            response.Code = Code.ParameterError;
    //            response.Message = response.Code.Description();
    //            return response;
    //        }

    //        string errMsg = "";
    //        Random rad = new Random();//实例化随机数产生器rad；
    //        int code = rad.Next(1000, 10000);
    //        string message = "您的短信验证码是：" + code;

    //        //记录当前信息入库
    //        SMSVCode smscode = new SMSVCode() { MallID = mallID, Mobile = mobile, VCode = code.ToString(), SMSType = smsType };
    //        await smsvcRepAsync.InsertAsync(smscode);
    //        //发送短信
    //        bool sok = Mallcoo.CMS.SMS.RPC.SMSServiceProxy.SendByMallID(mallID, mobile, message, out errMsg);
    //        response.Code = Code.Success;
    //        response.Message = response.Code.Description();
    //        if (!sok)
    //        {
    //            response.Code = Code.Failure;
    //            response.Message = errMsg;
    //        }
    //        return response;
    //    } 

    //    #endregion
    //}
}
