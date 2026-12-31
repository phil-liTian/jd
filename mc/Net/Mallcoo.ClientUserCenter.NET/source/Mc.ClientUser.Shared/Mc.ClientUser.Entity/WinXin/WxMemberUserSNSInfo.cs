using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.WinXin
{
    /// <summary>
    /// 微信会员用户关系表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMemberUserSNSInfo : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 用户会员业务池ID
        /// </summary>
        public long UserBusinessID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 微信会员卡Code
        /// </summary>
        public string WxCode { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡模板ID
        /// </summary>
        public string MemberCardTemplateID { get; set; }
        /// <summary>
        /// 微信用户会员卡状态（NOT_ACTIVATE：未激活；EFFECTIVE：生效中；EXPIRE：已过期；UNAVAILABLE：已失效；DELETE：已删除；IMPORTED：已导入）
        /// </summary>
        public string WxUserCardStatus { get; set; }
        /// <summary>
        /// 微信昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 微信头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 微信会员平台开卡字段集合
        /// </summary>
        public List<WxMemberOpenCardField> OpenCardFieldList { get; set; }

        /// <summary>
        /// 微信AppID（小白盒半屏拉新场景使用）
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 是否需要等待微信端 CardConfirm 回调后再开卡（小白盒半屏拉新时为 true）
        /// </summary>
        public bool NeedCardConfirm { get; set; }

        #region 基础字段
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public WxMemberUserSNSInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    /// <summary>
    /// 微信会员平台开卡字段
    /// </summary>
    public class WxMemberOpenCardField 
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 字段值
        /// </summary>
        public string Value { get; set; }
    }
}
