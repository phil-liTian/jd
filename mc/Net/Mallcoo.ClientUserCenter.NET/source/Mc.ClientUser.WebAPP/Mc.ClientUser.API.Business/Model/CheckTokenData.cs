namespace Mc.ClientUser.API.Business.Model
{
    public class CheckTokenData
    {
        /// <summary>
        /// 是否是集团商场
        /// </summary>
        public bool IsGroup { get; set; }
        
        /// <summary>
        /// 是否是有效的商场（MallID和ProjectType校验通过）
        /// </summary>
        public bool IsAvailableMall { get; set; }
        
        /// <summary>
        /// 当前登录是否有效可用(Token)
        /// </summary>
        public bool IsAvailableToken { get; set; }
    }
}