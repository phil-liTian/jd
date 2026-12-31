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
    /// 微信会员卡配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMemberCardConfig : IAutoIncr<long>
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
        /// 配置类型（1:商场；2:集团；）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 是否开启微信会员卡功能
        /// </summary>
        public bool IsOpen { get; set; }
        /// <summary>
        /// 配置使用模式（1:商场独立微信会员卡；2:集团统一微信会员卡）
        /// </summary>
        public int ConfigUsageMode { get; set; }
        /// <summary>
        /// 公众号appId
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 微信支付账号
        /// </summary>
        public string WxPayAccount { get; set; }
        /// <summary>
        /// 品牌ID
        /// </summary>
        public string BrandID { get; set; }
        /// <summary>
        /// 品牌名称
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// 业务池品牌配置集合
        /// </summary>
        public List<WxBusinessPoolBrandConfig> BusPoolBrandConfigList { get; set; }

        #region 会员卡内容配置
        /// <summary>
        /// 会员卡Logo
        /// </summary>
        public string CardLogo { get; set; }
        /// <summary>
        /// 微信会员卡Logo
        /// </summary>
        public string WxCardLogo { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 会员码展示方式（0:不显示；1:二维码；2:条形码；）
        /// </summary>
        public int MemberCodeShowWays { get; set; }
        /// <summary>
        /// 卡背景图配置集合
        /// </summary>
        public List<CardBackgroundConfig> CardBackgroundConfigList { get; set; }
        /// <summary>
        /// 使用须知
        /// </summary>
        public string Instructions{ get; set; }
        /// <summary>
        /// 服务电话
        /// </summary>
        public string ServiceTelepPhone { get; set; }
        #endregion

        #region 开卡字段
        /// <summary>
        /// 微信会员卡开卡组件配置集合
        /// </summary>
        public List<WxOpenCardFieldConfig> WxOpenCardFieldList { get; set; }
        #endregion
        #region 会员权益
        /// <summary>
        /// 是否展示会员积分信息
        /// </summary>
        public bool IsShowBonus { get; set; }
        /// <summary>
        /// 积分标题
        /// </summary>
        public string BonusTitle { get; set; }
        /// <summary>
        /// 积分跳转文案
        /// </summary>
        public string BonusRedirectDesc { get; set; }
        /// <summary>
        /// 积分跳转系统功能组件
        /// </summary>
        public SysFunctionRes BonusRedirectSysFunctionRes { get; set; }
        /// <summary>
        /// 积分小程序AppID
        /// </summary>
        public string BonusRedirectMiniAppID { get; set; }
        /// <summary>
        /// 积分兑换文案
        /// </summary>
        public string BonusExchangeDesc { get; set; }
        /// <summary>
        /// 自助积分系统功能组件
        /// </summary>
        public SysFunctionRes BonusExchangeSysFunctionRes { get; set; }
        /// <summary>
        /// 自助积分小程序AppID
        /// </summary>
        public string BonusExchangeMiniAppID { get; set; }
        /// <summary>
        /// 是否展示会员优惠信息
        /// </summary>
        public bool IsShowPromotion { get; set; }
        /// <summary>
        /// 会员优惠栏目名称 (1:会员优惠；2:会员专享)
        /// </summary>
        public int PromotionName { get; set; }
        /// <summary>
        /// 会员优惠标题(1:会员活动；2:会员价)
        /// </summary>
        public int PromotionTitle { get; set; }
        /// <summary>
        /// 会员优惠文案
        /// </summary>
        public string PromotionDesc { get; set; }
        /// <summary>
        /// 会员优惠系统功能组件
        /// </summary>
        public SysFunctionRes PromotionSysFunctionRes { get; set; }
        /// <summary>
        /// 会员优惠小程序AppID
        /// </summary>
        public string PromotionMiniAppID { get; set; }
        #endregion
        #region 卡模板
        /// <summary>
        /// 会员卡模板ID
        /// </summary>
        public string MemberCardTemplateID { get; set; }
        #endregion
        #region 基础字段
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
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
        public WxMemberCardConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ConfigUsageMode = 1;
        }
    }

    /// <summary>
    /// 会员卡背景图
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardBackgroundConfig
    {
        /// <summary>
        /// 卡名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public Enum.CardLevel Level { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackgroundImage { get; set; }
        /// <summary>
        /// 微信背景图
        /// </summary>
        public string WxBackgroundImage { get; set; }
        /// <summary>
        /// 是否默认等级
        /// </summary>
        public bool IsDefault { get; set; }
    }

    /// <summary>
    /// 微信开卡组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxOpenCardFieldConfig
    {
        /// <summary>
        /// 字段
        /// </summary>
        public Enum.WxOpenCardField Field { get; set; }
        /// <summary>
        /// 是否开卡字段
        /// </summary>
        public bool IsOpenCard { get; set; }
    }

    /// <summary>
    /// 系统功能组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SysFunctionRes : IAutoIncr<long>
    {
        [BsonId]
        /// <summary>
        ///编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }

    /// <summary>
    /// 业务池品牌配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxBusinessPoolBrandConfig
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 子品牌ID
        /// </summary>
        public string BrandID { get; set; }
    }
}
