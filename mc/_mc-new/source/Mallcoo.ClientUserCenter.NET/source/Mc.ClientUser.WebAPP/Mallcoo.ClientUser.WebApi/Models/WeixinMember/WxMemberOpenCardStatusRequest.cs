using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class WxMemberOpenCardStatusRequest : RequestModel
    {
        public static WxMemberOpenCardStatusRequest Of(long mallId, string openId) => new WxMemberOpenCardStatusRequest()
        {
            MallID = mallId,
            OpenID = openId
        };
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
       
    }
}