using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity.Account;
using Mc.PayCenter.Util;
using System.Web;

namespace Mc.PayCenter.PaymentProvider.AccountProvider
{
    /// <summary>
    /// 京东白条分期用户账户相关
    /// </summary>
    [DependencyIoc(typeof(IAccountProvider), (int)PayChannel.JdaWhiteBill)]
    public class JdaWhiteBillAccountProvider : BaseAccountProvider<JdaPayAccount>
    {
        private IPayChannelUserRepository payChannelUserRepository;
        const string OPENURL = "https://bt.jd.com/v3/mobile/rGuide_initGuideMobile?autoSkip=true&";//白条开通的地址
        private static readonly string ClientDomain = GlobalConfigContainerUtil.Instance().ClientDomain;

        public JdaWhiteBillAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            payChannelUserRepository = ObjectFactory.GetInstance<IPayChannelUserRepository>(_services);
        }

        /// <summary>
        /// 白条开通流程
        /// </summary>
        /// <param name="signRequest"></param>
        /// <returns></returns>
        public override async Task<SignResponse> GetSignParams(SignRequest signRequest)
        {
            signRequest.PayChannel = (int)PayChannel.JdaWhiteBill;
            //新建小程序跳转地址
            var signRecord = await base.StoreRequestRecord(signRequest);
            string returnUrl = $"{ClientDomain}a/pay/" + signRequest.MallID + "/Sign/JdaResult/" + signRecord.ID;
            var account = await this.GetAccount(signRequest.MallID, (int)Enum.PayChannel.JdaWhiteBill);
            string openUrl = OPENURL;
            openUrl += "channelName=" + (string.IsNullOrEmpty(signRequest.ChannelName) ? account.ChannelName : signRequest.ChannelName);
            openUrl += "&returnUrl=" + HttpUtility.UrlEncode(returnUrl);
            openUrl += "&source=" + TurnJdSource(signRequest.DataSource);
            openUrl += "&secondCode=" + (string.IsNullOrEmpty(signRequest.SecondCode) ? account.SecondCode : signRequest.SecondCode);
            openUrl += "&extParam=01030103";//成功或者失败都是跳转到这个页面
            return new SignResponse()
            {
                SubmitHtml = openUrl
            };
        }

        /// <summary>
        /// 检查当前用户是否已经签约当前渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<CheckSignResponse> CheckSign(CheckSignRequest request)
        {
            CheckSignResponse result = new CheckSignResponse() { HasSign = false };
            var channelUser = await payChannelUserRepository.GetPayChannelUser(request.MallID, request.UserID, (int)PayChannel.JdaWhiteBill);
            if (channelUser != null)
            {
                result.HasSign = true;
            }
            return result;
        }

        /// <summary>
        /// 签约回调方法
        /// notify mallid|guid|IsSign|uid
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public override async Task<SignCallbackResult> SignCallback(string notify)
        {
            PayChannelUser channelUser = null;
            SignCallbackResult result = new SignCallbackResult();
            //将数据处理交给正常处理，处理异常的时候统一提示参数错误
            var strs = notify.Split('|');

            //选择签约记录
            var record = await GetStoreSignRequest(long.Parse(strs[0]), strs[1]);
            if (record == null)
            {
                throw new McPayException(ResponseCode.SignRequestNotFound);
            }

            try
            {
                channelUser = new PayChannelUser()
                {
                    AgrNo = "",
                    ChannelUserState = bool.Parse(strs[2]) ? ChannelUserState.Effective : ChannelUserState.invalid,
                    IsAllowNoSec = false,//当前这个字段没有意义
                    MallId = long.Parse(strs[0]),
                    MerchantSerialNo = "",
                    PayChannel = (int)PayChannel.JdaWhiteBill,
                    UserId = record.UserId,
                    Guid = strs[1]
                };
            }
            catch (Exception)
            {
                throw new McPayException(ResponseCode.ParameterError);
            }

            await payChannelUserRepository.AddPayChannelUser(channelUser);
            result.SuccessContent = "success";
            string businessUrl = UrlUtil.BuildUrl(record.ReturnUrl, "IsSignUp", bool.Parse(strs[2]).ToString());
            result.ReturnUrl = $"{ClientDomain}a/liteapp/{record.MallId }/navigateToMiniProgram?redirectUrl=" + HttpUtility.UrlEncode(businessUrl);
            return result;
        }

        #region 私有方法

        /// <summary>
        /// 转换京东数据类型
        /// </summary>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        private string TurnJdSource(int dataSource)
        {
            string result = string.Empty;
            switch (dataSource)
            {
                case 5: result = "WX_H5"; break;
                case 11: result = "WX_PG"; break;
                default: result = "WX_H5"; break;
            }
            return result;
        }

        #endregion
    }
}
