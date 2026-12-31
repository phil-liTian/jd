using Mc.MPUserIdentity.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 用户实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMSUser : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        ///历史密码
        /// </summary>
        public List<string> PasswordHistory { get; set; }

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
        /// 身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户
        /// </summary>
        public CMSUserType IdentityType { get; set; }

        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 角色名称，以逗号分隔(老版本冗余字段  新版本不使用)
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        ///关联商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        ///商场名称,逗号分隔(老版本冗余字段  新版本不使用)
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///关联商户ID,逗号分隔
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        ///商户名称,逗号分隔(老版本冗余字段  新版本不使用)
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
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Createtime { get; set; }

        /// <summary>
        ///最后登录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        ///最后登录IP
        /// </summary>
        public string LastLoginIP { get; set; }

        /// <summary>
        ///登录次数
        /// </summary>
        public int LoginCount { get; set; }

        /// <summary>
        ///状态,1:正常，0：未启用，-1：禁用
        /// </summary>
        public int Status { get; set; }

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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        /// 用户付费类型
        /// </summary>
        public CMSUserPayType PayType { get; set; }

        /// <summary>
        /// 用户登录系统版本（1：CMS定制版；2：MP标准版）
        /// </summary>
        public int SiteType { get; set; }

        /// <summary>
        /// E-mail
        /// </summary>
        public string Email { get; set; }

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
        /// 特殊标记  1=创建账号  2=批量开户  3=弱密码
        /// </summary>
        public int? Flag { get; set; }

        /// <summary>
        /// 谷歌令牌绑定
        /// </summary>
        public string GoogleAuthSecretKey { get; set; }

        /// <summary>
        /// 修改密码时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ModifyPasswordTime { get; set; }

        /// <summary>
        /// 后台用户构造函数
        /// </summary>
        public CMSUser()
        {
            Createtime = DateTime.Now;
            LoginCount = 0;
            Status = 1;
            MallIDList = new List<long>();
            GroupIDList = new List<long>();
            SubGroupIDList = new List<long>();
            ShopIDList = new List<long>();
            RoleIDList = new List<long>();
            Shortcuts = new List<string>();
            ShortcutsUrl = new List<string>();
            OpenCommentListTime = DateTime.Now.AddDays(-1);

            PayType = CMSUserPayType.UnPay;
            SiteType = 1;
            AuthType = 0;

            //ModifyPasswordTime = DateTime.Now;
        }
    }
}
