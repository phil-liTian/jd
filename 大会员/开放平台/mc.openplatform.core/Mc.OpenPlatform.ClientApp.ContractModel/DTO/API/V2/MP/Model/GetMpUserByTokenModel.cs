using Mc.MPUserIdentity.Enum;
using System.Collections.Generic;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.MP
{
    /// <summary>
    /// [获取用户信息接口]返回结果
    /// </summary>
    public class GetMpUserByTokenModel
    {
        /// <summary>
        /// 猫酷后台用户ID
        /// </summary>
        public long CmsUserID { get; set; }
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserId { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string Name { get; set; }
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
        /// 手机号码
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 权限列表
        /// </summary>
        public List<Permission> PermissionList { get; set; }
        /// <summary>
        /// 用户身份
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }
        public GetMpUserByTokenModel()
        {
            PermissionList = new List<Permission>();
        }
    }
}
