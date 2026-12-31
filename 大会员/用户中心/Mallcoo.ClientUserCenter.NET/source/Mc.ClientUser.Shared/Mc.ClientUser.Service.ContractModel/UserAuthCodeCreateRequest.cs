namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 生成用户授权码请求
    /// </summary>
    public class UserAuthCodeCreateRequest
    {
        public bool IsInvalid() => MallID < 1 || string.IsNullOrWhiteSpace(Mobile);
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}