namespace Mallcoo.LiteApp.ClientApp.WebSite.Util
{
    /// <summary>
    /// Apollo 用户中心登录校验参数（设置登录接口的使用模式）
    /// </summary>
    public class ApolloConfigForPassportVM
    {
        /// <summary>
        /// 严格模式下的商场ID集合：该模式下的商场不能使用LoginForThirdV2和LoginV3接口
        /// Apollo Key: MallIdForStrict
        /// </summary>
        public string MallIdForStrict { get; set; }
        
        /// <summary>
        /// 宽松模式下的商场ID集合，该模式下的商场访问LoginV3接口仅能使用：手机验证码 | 加密手机号 方式
        /// Apollo Key: MallIdForLimit
        /// </summary>
        public string MallIdForLimit { get; set; }
    }
}