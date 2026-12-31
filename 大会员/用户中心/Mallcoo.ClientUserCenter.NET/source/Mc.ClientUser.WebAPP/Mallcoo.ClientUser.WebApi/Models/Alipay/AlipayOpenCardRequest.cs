using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public sealed class AlipayOpenCardRequest : RequestModel
    {
        /// <summary>
        /// 验证通过
        /// </summary>
        /// <returns></returns>
        private bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(AppID)
                   && !string.IsNullOrWhiteSpace(AuthCode)
                   && !string.IsNullOrWhiteSpace(RequestID)
                   && !string.IsNullOrWhiteSpace(Scope)
                   && MallID > 0;
        }

        /// <summary>
        /// 是否包含自动积分授权的scope
        /// </summary>
        /// <returns></returns>
        public bool IsContainsAutoIntegralAuth()
        {
            return Scope.IsTruthy() && (Scope.Contains("mall_vip_points") || Scope.Contains("mall_smart_points"));
        }

        /// <summary>
        /// 参数验证失败
        /// </summary>
        /// <returns></returns>
        public bool IsInvalid() => !IsValid();
        
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝授权AuthCode
        /// </summary>
        public string AuthCode { get; set; }
        
        /// <summary>
        /// 支付宝领卡信息RequestID
        /// </summary>
        public string RequestID { get; set; }
        
        /// <summary>
        /// 支付宝授权scope
        /// </summary>
        public string Scope { get; set; }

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
        /// 1|静默登录 2|快捷登录
        /// </summary>
        public int LoginType { get; set; } = 2;

        /// <summary>
        /// 是否接入风控中心
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 同盾所需参数
        /// </summary>
        public string TDBlackBox { get; set; }
    }
}