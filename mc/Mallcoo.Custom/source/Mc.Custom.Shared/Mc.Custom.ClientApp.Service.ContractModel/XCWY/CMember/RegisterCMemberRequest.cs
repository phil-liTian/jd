namespace Mc.Custom.ClientApp.Service.ContractModel.XCWY.CMember
{
    /// <summary>
    /// 
    /// </summary>
    public class RegisterCMemberRequest : BaseRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long userID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string channelCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string channelName { get; set; }
        /// <summary>
        /// 微信小程序的 openID
        /// </summary>
        public string wxOpenId { get; set; }
        /// <summary>
        /// 微信平台的 UnionId
        /// </summary>
        public string wxUnionId { get; set; }
        /// <summary>
        /// 微信公众号的 openId
        /// </summary>
        public string wxServiceId { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RegisterCMemberResponse : ResponseModel<RegisterCMemberEntity>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class RegisterCMemberEntity
    {
        public string businessMemberId { get; set; }
        public string memberId { get; set; }
        public string mobile { get; set; }
        public string businessCode { get; set; }
        public string activationTime { get; set; }
        public string userToken { get; set; }
    }
}
