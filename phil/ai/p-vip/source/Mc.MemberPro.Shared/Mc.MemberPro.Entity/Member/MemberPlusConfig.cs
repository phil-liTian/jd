using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusConfig : BaseMallEntity
    {
        #region 基本信息
        /// <summary>
        /// 付费会员名称/标题（例：超级会员）
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 付费会员简称
        /// </summary>
        public string SubTitle { get; set; }

        #region 个人中心付费会员入口配置
        /// <summary>
        /// 付费会员宣传文案/描述（未开通用户宣传文案）
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 未开通用户跳转链接 类别
        /// </summary>
        public ConfigDescType DescType { get; set; }
        /// <summary>
        /// 未开通用户跳转链接 Url
        /// </summary>
        public string DescUrl { get; set; }
        #endregion

        /// <summary>
        /// 付费会员图标（生效状态下的）
        /// </summary>
        public string EnabledPhoto { get; set; }
        /// <summary>
        /// 付费会员图标（未购买、过期、已冻结状态下的）
        /// </summary>
        public string DisabledPhoto { get; set; }

        /// <summary>
        /// 付费会员标签
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// 允许到期前变更付费会员卡级
        /// </summary>
        public bool CardSwitch { get; set; }

        /// <summary>
        /// 变更卡级提前天数
        /// </summary>
        public int ChangeCardAdvanceDay { get; set; }

        /// <summary>
        /// 是否显示兑换码总开关（新版），默认开启
        /// </summary>
        public bool IsShowRedeem { get; set; }

        /// <summary>
        /// 首页显示兑换码入口（旧版，保留）
        /// </summary>
        public bool IsShowRedeemIndex { get; set; }

        /// <summary>
        /// 购买页显示兑换码入口（旧版，保留）
        /// </summary>
        public bool IsShowRedeemConfirm { get; set; }

        /// <summary>
        /// 分享入口开关，默认关闭
        /// </summary>
        public bool IsShare { get; set; }

        /// <summary>
        /// 新增显示权益适用的卡级
        /// </summary>
        public bool IsShowCardLevelOnPrivilege { get; set; }

        #region 废弃
        /// <summary>
        /// 付费会员详情页头图
        /// </summary>
        [Obsolete("换成 SlideShowList")]
        public string PageDetailPhoto { get; set; }
        /// <summary>
        /// 付费会员详情页跳转链接
        /// </summary>
        [Obsolete("换成 SlideShowList")]
        public string PageDetailUrl { get; set; }
        #endregion

        /// <summary>
        /// 付费会员轮播图
        /// </summary>

        public List<SlideShow> SlideShowList { get; set; }

        /// <summary>
        ///  付费会员首页菜单栏
        /// </summary>
        public List<SlideShow> PageMenuList { get; set; }

        /// <summary>
        /// 付费会员详细介绍URL
        /// </summary>
        public string DetailUrl { get; set; }
        #endregion

        #region 购买/续费
        ///// <summary>
        ///// 价格规格  移到PriceSpec中，通过MallID关联
        ///// </summary>
        public List<PriceSpec> PriceSpecList { get; set; }

        /// <summary>
        /// 付费会员购买/续费页头图
        /// </summary>
        public string PageBuyPhoto { get; set; }
        /// <summary>
        /// 付费会员购买/续费页跳转链接
        /// </summary>
        public string PageBuyUrl { get; set; }

        /// <summary>
        /// 到期前多少天内允许续费
        /// </summary>
        public int RebuyDayBeforeExpired { get; set; }

        /// <summary>
        /// 允许续费（true：允许，false：不允许）
        /// </summary>
        public bool AllowRenew { get; set; }
        /*
        /// <summary>
        /// 到期前多少天提醒续费（大于0提醒，否则不提醒）
        /// </summary>
        public int NoticeDayBeforeExpired { get; set; }
        */

        /// <summary>
        /// 价格规格 - 数据已迁移到PriceSpec表中，字段用于刷数据
        /// </summary>
        //public List<PriceSpec> PriceSpecList { get; set; }
        #endregion

        /// <summary>
        /// 允许使用优惠券（true：允许，false：不允许）
        /// </summary>
        public bool AllowCoupon { get; set; }

        #region 协议

        /// <summary>
        /// 购买协议默认勾选
        /// </summary>
        public bool AgreementSelected { get; set; }
        /// <summary>
        /// 协议名称
        /// </summary>
        public string AgreementName { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string Agreement { get; set; }
        #endregion

        /// <summary>
        /// 退款审核
        /// </summary>
        public bool IsRefundAudit { get; set; }

        public MemberPlusConfig()
        {
        }
    }

    #region 付费会员首页轮播图
    /// <summary>
    /// 轮播图
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SlideShow
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 图片url
        /// </summary>
        public string PhotoUrl { get; set; }
    }
    #endregion

}
