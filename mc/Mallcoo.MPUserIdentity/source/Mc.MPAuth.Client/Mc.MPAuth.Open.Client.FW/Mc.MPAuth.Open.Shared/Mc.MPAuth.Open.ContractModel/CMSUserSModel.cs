using System;
using System.Collections.Generic;

namespace Mc.MPAuth.Open.ContractModel
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class CMSUserSModel
    {
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public string OpenUserId { get; set; }
        /// <summary>
        /// 登录名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 昵称，显示名称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public string Company { get; set; }
        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        ///电子邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 用户身份
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        /// <summary>
        ///状态,1:正常，0：未启用，-1：禁用
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 角色名称，以逗号分隔
        /// </summary>
        public string RoleName { get; set; }
        /// <summary>
        /// 商场列表
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 用户商户列表
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 集团列表
        /// </summary>
        public List<long> GroupIDList { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 本地私有化CRM商场配置关系
        /// </summary>
        public List<MallSimpleModel> UserMallList { get; set; }
        /// <summary>
        /// 本地私有化CRM集团配置关系
        /// </summary>
        public List<MallGroupSimpleModel> UserMallGroupList { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public List<long> SubGroupIDList { get; set; }
    }
}
