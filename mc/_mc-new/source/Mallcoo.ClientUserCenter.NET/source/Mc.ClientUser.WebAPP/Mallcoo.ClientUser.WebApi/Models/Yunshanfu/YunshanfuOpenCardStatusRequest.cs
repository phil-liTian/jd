using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public class YunshanfuOpenCardStatusRequest : RequestModel
    {
        public static YunshanfuOpenCardStatusRequest Of(long mallId, long uid, string openId, string mobile) => new YunshanfuOpenCardStatusRequest()
        {
            MallID = mallId,
            UID = uid,
            OpenID = openId,
            Mobile = mobile
        };
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 云闪付用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UID { get; set; }
        
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}