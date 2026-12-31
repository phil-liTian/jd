using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public class YunshanfuCardActivateRequest : RequestModel
    {
        public bool IsInvalid() => !IsValid();

        public bool IsValid()
        {
            return MallID > 0 && UserID > 0 && OpenID.IsTruthy();
        }

        /// <summary>
        /// 验签成功校验
        /// </summary>
        /// <returns></returns>
        public bool IsValidSign()
        {
            return !string.IsNullOrWhiteSpace(OpenID)
                   && !string.IsNullOrWhiteSpace(SignID)
                   && AesOpenIdUtil.FromEncrypt(SignID).DecryptID == OpenID;
        }
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }
        
        /// <summary>
        /// 云闪付用户ID
        /// </summary>
        public string OpenID { get; set; }
        
        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
    }
}