using Mc.MPUserIdentity.Enum;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MP
{
    /// <summary>
    /// [获取Token和用户信息接口]返回结果
    /// </summary>
    public class GetMpUserTokenModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserId { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        /// 用户身份
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long McShopID { get; set; }
        /// <summary>
        /// 外部ID
        /// </summary>
        public string DevShopID { get; set; }
    }
}
