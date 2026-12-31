using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class CMSUserSModel
    {

        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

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
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
        /// </summary>
        public CMSUserType IdentityType { get; set; }
        
        /// <summary>
        /// 用户付费类型(BI使用)
        /// </summary>
        public CMSUserPayType PayType { get; set; }

        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 角色名称，以逗号分隔
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        ///关联商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        
        /// <summary>
        ///关联商场(CMS中使用)
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///状态,1:正常，0：未启用，-1：禁用
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        ///关联商户ID,逗号分隔
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 关联商家(CMS中使用)
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 集团商场ID
        /// </summary>
        public List<long> GroupIDList { get; set; }
        /// <summary>
        /// 子集团商场ID
        /// </summary>
        public List<long> SubGroupIDList { get; set; }

        /// <summary>
        /// 组织架构ID集合
        /// </summary>
        public List<long> OrgIDList { get; set; }
        /// <summary>
        /// 组织名称
        /// </summary>
        public string OrgName { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Createtime { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        ///最后登录IP
        /// </summary>
        public string LastLoginIP { get; set; }

        /// <summary>
        /// 登录次数
        /// </summary>
        public int LoginCount { get; set; }

        /// <summary>
        /// 快捷功能
        /// </summary>
        public List<string> Shortcuts { get; set; }

        /// <summary>
        /// 快捷功能Url地址
        /// </summary>
        public List<string> ShortcutsUrl { get; set; }

        /// <summary>
        /// 打开评论列表的最新一次时间
        /// </summary>
        public DateTime OpenCommentListTime { get; set; }

        /// <summary>
        /// 公众号内的身份标识
        /// </summary>
        public string WeiXinOpenID { get; set; }
        /// <summary>
        /// 微信用户通用身份标识
        /// </summary>
        public string WeiXinUnionID { get; set; }
        /// <summary>
        /// 微信小程序身份标识
        /// </summary>
        public string WeiXinLiteOpenID { get; set; }

        /// <summary>
        /// 是否是超级管理员(2016/5/30 Allen add)
        /// </summary>
        public bool IsSupperAdmin { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 用户登录系统版本（1：CMS定制版；2：MP标准版）
        /// </summary>
        public int SiteType { get; set; }

        /// <summary>
        /// 用户新增时传入值(仅限新增时使用)
        /// </summary>
        public string UserAddPassword { get; set; }

        /// <summary>
        /// 是否已经激活1:未激活，2:已激活
        /// </summary>
        public int IsActivation { get; set; }

        /// <summary>
        /// 用户认证来源  0：猫酷创建  1.第三方认证
        /// </summary>
        public int AuthType { get; set; }
        /// <summary>
        /// 第三方认证联登ID
        /// </summary>
        public string AuthID { get; set; }
        /// <summary>
        /// 修改密码时间
        /// </summary>
        public DateTime? ModifyPasswordTime { get; set; }
        /// <summary>
        /// 数据权限
        /// </summary>
        public DataPermissionModel DataPermission { get; set; }
    }
}
