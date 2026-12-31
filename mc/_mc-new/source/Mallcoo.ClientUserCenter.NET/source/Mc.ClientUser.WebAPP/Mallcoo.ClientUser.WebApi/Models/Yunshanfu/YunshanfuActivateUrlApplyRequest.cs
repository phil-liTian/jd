using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public class YunshanfuActivateUrlApplyRequest : RequestModel
    {
        /// <summary>
        /// 云闪付小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 云闪付开卡成功回调通知接口
        /// </summary>
        public string CallbackUrl { get; set; }
    }
}