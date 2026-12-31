namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public sealed class YunshanfuUserTokenData
    {
        /// <summary>
        /// 云闪付用户ID
        /// </summary>
        public string OpenID { get; set; }
        
        /// <summary>
        /// 云闪付用户AccessToken
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
    }
}