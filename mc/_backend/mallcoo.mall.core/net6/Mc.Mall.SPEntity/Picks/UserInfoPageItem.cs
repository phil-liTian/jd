using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class UserInfoPageItem : BasePageItem
    {
        /// <summary>
        /// 会员信息样式（1左头像无底图、2左头像加底图、3中头像加底图）
        /// </summary>
        public int UserInfoStyle { get; set; }
        /// <summary>
        /// 会员信息背景图类型
        /// </summary>
        [Obsolete]
        public UserInfoBgType BgType { get; set; }
        /// <summary>
        /// 会员信息背景图
        /// </summary>
        public string UserInfoBgPhoto { get; set; }
        /// <summary>
        /// 登录后是否显示会员卡卡样,true为显示
        /// </summary>
        public bool? HasCardBg { get; set; }
        /// <summary>
        /// 会员信息中的按钮列表，收藏店铺、新消息、签到这三个按钮，此前的数据为null显示全部。
        /// 新功能保存之后就算全部隐藏也是有数据的，只是display=false而已
        /// </summary>
        public List<UserInfoButton> ButtonList { get; set; }

        /// <summary>
        /// 扩展图片列表，目前用于样式4的图片列表
        /// </summary>
        public List<FunctionButton> ButtonListExt { get; set; }
        /// <summary>
        /// 辅助文字颜色
        /// </summary>
        public string SubFontColor { get; set; }
        /// <summary>
        /// 账号设置图标
        /// </summary>
        public string SetUpIcon { get; set; }
        /// <summary>
        /// 会员卡使用图标
        /// </summary>
        public string CardIcon { get; set; }
        /// <summary>
        /// 是否显示付费会员
        /// </summary>
        public bool IsSeniorMember { get; set; } 
        /// <summary>
        /// 付费会员配置信息
        /// </summary>
        public PaidMemberInfo SeniorMember { get; set; }

        /// <summary>
        /// 会员等级背景颜色
        /// </summary>
        public string GradeBgColor { get; set; }

        public UserInfoPageItem()
        {
            PageAsse = PageAsse.UC_UserInfo;
            SeniorMember = new PaidMemberInfo();
        }
    }

    /// <summary>
    /// 付费会员设置
    /// </summary>
    public class PaidMemberInfo {
        /// <summary>
        /// 付费会员背景图片
        /// </summary>
        public string BgPhoto { get; set; }
        /// <summary>
        /// 付费会员背景颜色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 左侧图标
        /// </summary>
        public string LeftIcon { get; set; }
        /// <summary>
        /// 已开通付费会员标题
        /// </summary>
        public List<TitleContent> Content { get; set; }

        public PaidMemberInfo() {
            Content = new List<TitleContent> ();
        }

    }
    /// <summary>
    /// 标题
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TitleContent {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 主标题 属性
        /// </summary>
        public List<PageBuild.Attribute>  Attributes { get; set; }
        /// <summary>
        /// 副标题 属性
        /// </summary>
        public List<PageBuild.Attribute> SubAttributes { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 跳转链接类型
        /// </summary>
        public int LinkType { get; set; }
        /// <summary>
        /// 自定义链接
        /// </summary>
        public string LinkUrl { get; set; }

        public TitleContent() {
            LinkType = 1;
            Attributes = new List<PageBuild.Attribute>();
            SubAttributes = new List<PageBuild.Attribute>();
        }
    }
}
