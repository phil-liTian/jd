using Mc.MPUserIdentity.Enum;
using System.Collections.Generic;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    /// <summary>
    /// [通过用户ID获取用户信息接口]返回结果
    /// </summary>
    public class GetMpUserByOpenUserIDModel
    {
        /// <summary>
        ///猫酷用户ID
        /// </summary>
        public long ID { get; set; }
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
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 角色名称，以逗号分隔
        /// </summary>
        public string RoleName { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public List<long> GroupIDList { get; set; }
        /// <summary>
        /// 私有化CRM集团ID
        /// </summary>
        public List<long> PrivateCRMGroupIDList { get; set; }
        /// <summary>
        /// 用户集团信息
        /// </summary>
        public List<MallGroupSimpleModel> UserMallGroupList { get; set; }
        /// <summary>
        /// 商场主数据ID
        /// </summary>
        public List<long> MainMallIDList { get; set; }
        /// <summary>
        /// 猫库商场ID
        /// </summary>
        public List<long> McMallIDList { get; set; }
        /// <summary>
        /// 对外商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 私有化CRM商场ID
        /// </summary>
        public List<long> PrivateCRMMallIDList { get; set; }
        /// <summary>
        /// 用户商场信息
        /// </summary>
        public List<MallSimpleModel> UserMallList { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 用户身份
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        /// <summary>
        ///状态,1:正常，0：未启用，-1：禁用
        /// </summary>
        public int Status { get; set; }

        public GetMpUserByOpenUserIDModel()
        {
            UserMallGroupList = new List<MallGroupSimpleModel>();
            UserMallList = new List<MallSimpleModel>();

        }
    }
}
