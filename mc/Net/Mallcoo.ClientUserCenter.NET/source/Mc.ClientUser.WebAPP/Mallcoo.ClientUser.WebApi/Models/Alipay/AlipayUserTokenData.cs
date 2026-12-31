namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public sealed class AlipayUserTokenData
    {
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
        
        /// <summary>
        /// 支付宝用户AccessToken
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
    }
}