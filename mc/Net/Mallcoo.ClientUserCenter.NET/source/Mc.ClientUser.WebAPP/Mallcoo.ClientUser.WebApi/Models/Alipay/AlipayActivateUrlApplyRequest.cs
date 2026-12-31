using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayActivateUrlApplyRequest : RequestModel
    {
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 支付宝开卡成功回调通知接口
        /// </summary>
        public string CallbackUrl { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 1|静默登录 2|快捷登录  3|短信验证码登陆后的领卡动作
        /// </summary>
        public int LoginType { get; set; } = 2;

        /// <summary>
        /// 是否接入风控中心 1|表示接入风控中心，需要风控拦截
        /// </summary>
        public int UseRiskControl { get; set; } = 0;

        /// <summary>
        /// 同盾所需参数
        /// </summary>
        public string TDBlackBox { get; set; }
    }
}