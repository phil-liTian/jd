using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliWapPayV1:AliPayRequestV1
    {
        public AliWapPayV1()
        {
            AppPay = "Y";
            NotifyUrl = AliPayConfig.NotifyUrlV1;
            ServerUrl = AliPayConfig.PayServerUrlV1;
            Service = "alipay.wap.create.direct.pay.by.user";
        }

        /// <summary>
        /// 页面跳转同步通知地址（支付成功或失败页面）
        /// </summary>
        [HttpParam("return_url")]
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 用户付款余中退出返回商户网站的地址(可设订单详情页)
        /// </summary>
        [HttpParam("show_url")]
        public string ShowUrl { get; set; }
        /// <summary>
        /// 尝试唤起支付宝客户端进行支付，若用户未安装支付宝，则继续使用wap收银台进行支付
        /// </summary>
        [HttpParam("app_pay")]
        public string AppPay { get; set; }
        /// <summary>
        /// 旧版手机网站支付网关
        /// </summary>
        public string ServerUrl { get; set; }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            base.Init(order, account);
            ReturnUrl = Util.GlobalConfigContainerUtil.Instance().ReturnUrl;
            ShowUrl = Util.GlobalConfigContainerUtil.Instance().ReturnUrl;
        }
    }
}
