using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信3x5菜单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinMenu : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID{ get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long? ShopID{ get; set; }

        /// <summary>
        /// 菜单名
        /// </summary>
        public string Name{ get; set; }

        /// <summary>
        /// 菜单状态
        /// </summary>
        public Status Status{ get; set; }

        /// <summary>
        /// 3x5菜单
        /// </summary>
        public List<WeixinButton> ButtonList{ get; set; }

        /// <summary>
        /// 上次发布时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PubTime{ get; set; }

        /// <summary>
        /// 微信菜单发布状态
        /// </summary>
        public WeixinMenuPubStatus PubStatus { get; set; }

        /// <summary>
        /// 是否使用中，用于优先排序
        /// </summary>
        public bool IsUsing { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID{ get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator{ get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{ get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID{ get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator{ get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public WeixinMenu()
        {
            ButtonList = new List<WeixinButton>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Freezed;
            PubStatus = WeixinMenuPubStatus.Normal;
        }
    }

    /// <summary>
    /// 微信3x5菜单按钮
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinButton
    {
        /// <summary>
        /// 按钮类型：url:跳转URL|text：返回文本|article：返回图文列表|custom：自定义 |sysfunc：系统功能（发布时以url发布）
        /// </summary>
        public string CmsType{ get; set; }

        /// <summary>
        /// 关联内容的ID
        /// </summary>
        public long RefID{ get; set; }

        /// <summary>
        /// 状态，（1：上线(显示)，0：下线(不显示)）
        /// </summary>
        public int MenuStatus{ get; set; }

        /// <summary>
        /// 按钮返回文本消息
        /// </summary>
        public string Text{ get; set; }

        #region 微信保留字段
        /// <summary>
        /// 菜单名称
        /// </summary>
        public string Name{ get; set; }

        /// <summary>
        /// 菜单类型：click：点击推事件|view：跳转URL|scancode_push：扫码推事件|scancode_waitmsg：扫码推事件且弹出“消息接收中”提示框
        /// |pic_sysphoto：弹出系统拍照发图|pic_photo_or_album：弹出拍照或者相册发图|pic_weixin：弹出微信相册发图器|location_select：弹出地理位置选择器
        /// </summary>
        public string Type{ get; set; }

        /// <summary>
        /// 菜单事件按钮返回值   
        /// </summary>
        public string Key{ get; set; }

        /// <summary>
        /// 按钮跳转的url地址
        /// </summary>
        public string Url{ get; set; }

        /// <summary>
        /// 小程序路径appid
        /// </summary>
        public string appid { get; set; }
        /// <summary>
        /// 小程序路径
        /// </summary>
        public string pagepath { get; set; }

        /// <summary>
        /// 子菜单按钮集合
        /// </summary>
        public List<WeixinButton> sub_button{ get; set; }
        #endregion

        #region 系统功能资源
        public long SysResID { get; set; }
        /// <summary>
        /// 此字段不存储，仅为了便于js提交数据
        /// </summary>
        [BsonIgnore]
        public SysfunctionRes SysRef { get; set; }
        #endregion

        /// <summary>
        /// 具体系统功能，null表示非系统功能
        /// </summary>
        public ActivityType? ActivityType { get; set; }

        /// <summary>
        /// 活动优惠一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 活动优惠二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 小程序按钮
        /// </summary>
        public MiniprogramWeixinButton Miniprogram { get; set; }
    }

    /// <summary>
    /// 小程序按钮
    /// </summary>
    public class MiniprogramWeixinButton
    {
        /// <summary>
        /// 是否第三方小程序
        /// </summary>
        public bool IsThird { get; set; }

        #region 本商场小程序
        /// <summary>
        /// 详情链接：1|系统功能，2|自定义链接
        /// </summary>
        public int LinkType { get; set; }
        /// <summary>
        /// 具体系统功能
        /// </summary>
        public ActivityType? ActivityType { get; set; }
        /// <summary>
        /// 自定义链接
        /// </summary>
        public string InnerUrl { get; set; }
        #endregion

    }
}
