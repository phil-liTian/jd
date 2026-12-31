using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class MallConfig : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 是否需要商品审核上下架
        /// </summary>
        public bool? IsProductChangeOnSale { get; set; }

        /// <summary>
        /// 订单流水号前缀
        /// </summary>
        public string OrderNoPrefix { get; set; }

        #region 订单退款相关配置
        /// <summary>
        /// 允许线上退货 （Ture：支持提货后退款，False：不支持，默认不支持）
        /// </summary>
        public bool? IsAllowOfflineReturn { get; set; }

        /// <summary>
        /// 退货审核短信提醒 手机号
        /// </summary>
        public string OrderReturnPhone { get; set; }

        /// <summary>
        /// 退货审核短信提醒 短信模板
        /// </summary>
        public string OrderReturnSmsTemplate { get; set; }

        /// <summary>
        /// 退货成功是否通知客户
        /// </summary>
        public bool? IsNoticeCustomer { get; set; }

        /// <summary>
        /// 退货成功短信模板
        /// </summary>
        public string NoticeCustomerSmsTemplate { get; set; }

        /// <summary>
        /// 退货文案
        /// </summary>
        public string RefundText { get; set; }

        /// <summary>
        /// 搜索预设文案
        /// </summary>
        public string SearchDefault { get; set; }

        /// <summary>
        /// 商场活动公告文案
        /// </summary>
        public string NoticeText { get; set; }

        /// <summary>
        /// 友情提醒文案
        /// </summary>
        public string ReminderText { get; set; }
        #endregion

        #region 运费与积分兑换比例配置
        /// <summary>
        /// 运费兑换积分比例(运费)
        /// </summary>
        public decimal Freight { get; set; }

        /// <summary>
        /// 运费兑换积分比例(积分)
        /// </summary>
        public decimal Rate { get; set; }
        #endregion

        /// <summary>
        /// 积分兑换说明
        /// </summary>
        public string BonusText { get; set; }

        /// <summary>
        /// 兑换码说明
        /// </summary>
        public string RedeemCodeText { get; set; }

        /// <summary>
        /// 商场自定义编码
        /// </summary>
        public string MallCode { get; set; }

        /// <summary>
        /// 是否停止部分相关接口服务（True：停止，默认是False：不停止）
        /// 目前受此开关管控的是兑良票和下订单流程
        /// 此开关打开时，会停止兑良票和下订单流程并返回用户相关提示
        /// </summary>
        public bool IsStopService { get; set; }

        /// <summary>
        /// 客服开启状态
        /// The status of customer service. Open:1  Close:2
        /// </summary>
        public CustomerServiceStatus? CustServiceStatus { get; set; }

        /// <summary>
        /// 七鱼云客服网站接入代码
        /// </summary>
        public string QiyukfCode { get; set; }

        /// <summary>
        /// 暂不开通七鱼云客服
        /// </summary>
        public string QiyukfCode2 { get; set; }

        /// <summary>
        /// 是否为积分商城的商场（需要跟原先良食局的配置分开）
        /// </summary>
        public bool IsPointMall { get; set; }

        #region 商品积分金额换算比率
        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }
        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }
        #endregion

        #region other

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }
        #endregion
        /// <summary>
        /// 会员专享
        /// </summary>
        public bool? IsVipOnly { get; set; }

        #region 商户C端展示配置
        /// <summary>
        /// 是否在C端首页展示商户模块（true/null：展示，false：不展示）
        /// </summary>
        public bool? IsShowShopList { get; set; }

        /// <summary>
        /// C端展示商户模块的标题
        /// </summary>
        public string ShowShopTitle { get; set; }
        #endregion

        #region 分账开关和商场主账号设置

        /// <summary>
        /// 是否开启分账
        /// </summary>
        public bool IsOpenRebate { get; set; }

        /// <summary>
        /// 商场主账号
        /// </summary>
        public long? MallMainAccount { get; set; }

        /// <summary>
        /// 平台账号 - 用于收款公共商品库商品
        /// </summary>
        public long? PlatformAccount { get; set; }

        /// <summary>
        /// 京东速配运费账号 - 用于收款京东速配运费
        /// </summary>
        public long? JDSendPostFeeAccount { get; set; }

        #region 商场抽佣相关配置
        /// <summary>
        /// 支持商场抽佣（true：支持，false：不支持）
        /// </summary>
        public bool SupportMallBrokerage { get; set; }

        /// <summary>
        /// 商场抽佣收款账户
        /// </summary>
        public string MallBrokerageAccount { get; set; }

        /// <summary>
        /// 商场统一抽佣比例
        /// </summary>
        public double MallBrokerageScale { get; set; }

        #endregion

        /// <summary>
        /// 商场抽佣商户号（集团公共库）
        /// </summary>
        public string MallBrokerageMerchant { get; set; }

        /// <summary>
        /// 商场抽佣商户号 对应账号名称（集团公共库）
        /// </summary>
        public string MallBrokerageMerchantName { get; set; }

        #endregion

        /// <summary>
        /// 商场自定义名称
        /// </summary>
        public string MallCustomName { get; set; }

        /// <summary>
        /// 商场是否使用公共库（true：使用，false：不使用）
        /// </summary>
        public bool IsUsePCL { get; set; }

        /// <summary>
        /// 是否隐藏公共库商品展示
        /// </summary>
        public bool HidePCL { get; set; }

        #region 记录优惠核是否开启标记
        /// <summary>
        /// 优惠券是否开启
        /// </summary>
        public bool IsOpenPromotion { get; set; }
        /// <summary>
        /// 是否开启满减
        /// </summary>
        public bool IsOpenMoneyOff { get; set; }

        /// <summary>
        /// 是否开启积分动态抵扣
        /// </summary>
        public bool IsOpenPointDeduction { get; set; }

        /// <summary>
        /// 是否开启勋章
        /// </summary>
        public bool IsOpenMedal { get; set; }
        #endregion

        /// <summary>
        /// 是否开启自提配置 （废弃）
        /// </summary>
        public bool IsOpenPickUpSetting { get; set; }

        /// <summary>
        /// 优惠活动是否在优惠核心那边建立互斥关系
        /// </summary>
        public List<int> Rules { get; set; }

        /// <summary>
        /// 是否支持积分动态抵扣
        /// </summary>
        public bool IsSupportPointDeduction { get; set; }

        /// <summary>
        /// 是否已经添加默认标签
        /// </summary>
        public bool IsSettedLabel { get; set; }

        /// <summary>
        /// 是否支持线上开发票 true表示支持
        /// </summary>
        public bool IsSupportInvoice { get; set; }

        /// <summary>
        /// 是否支持 线上开增值税开票（前提 IsSupportInvoice=true）
        /// </summary>
        public bool IsSupportVAT { get; set; }

        /// <summary>
        /// 允许第三方商品导入类型
        /// </summary>
        public ProductSource3TP AllowThirdProductType { get; set; }

        /// <summary>
        /// 允许第三方商品导入类型
        /// </summary>
        public List<ProductSource3TP> AllowThirdProductTypeList { get; set; }

        /// <summary>
        /// 是否隐藏评论入口
        /// </summary>
        public bool IsHideCommont { get; set; }

        /// <summary>
        /// 企业微信专属客服配置ID (仅酉无忌)
        /// </summary>
        public long QyWxConfigID { get; set; }

        /// <summary>
        /// 优惠券与满减是否支持叠加 true表示支持
        /// </summary>
        public bool CouponAndMoneyOff { get; set; }


        #region 全场会员限制

        /// <summary>
        /// 全场会员限制
        /// </summary>
        public bool AllMemberLimit { get; set; }

        /// <summary>
        /// 商场会员卡权限
        /// </summary>
        public List<long> MallCardLevels { get; set; }

        /// <summary>
        /// 付费会员权限
        /// </summary>
        public List<long> VIPCardLevels { get; set; }

        #endregion

        /// <summary>
        /// 餐饮类商品
        /// </summary>
        public bool TakeOutProduct { get; set; }

        /// <summary>
        /// 是否隐藏商品划线价
        /// </summary>
        public bool HideMarkPrice { get; set; }

        /// <summary>
        /// 星河支付 跨店铺支付是传
        /// </summary>
        public string XHPayChannelId { get; set; }


        /// <summary>
        /// 是否开启微信小程序物流助手
        /// </summary>
        public bool OpenWxMiniExpress { get; set; }

        /// <summary>
        /// 微信小程序AppID
        /// </summary>
        public string WxMiniAppID { get; set; }

        /// <summary>
        /// 商场是否使用集团公共库（true：使用，false：不使用）
        /// </summary>
        public bool IsUseGroup { get; set; }

        /// <summary>
        /// 购物车引导跳转地址
        /// 当购物车清空时，点击去购物按钮后的跳转页面（建议跳转电商首页）
        /// </summary>
        public string CartGuideLink { get; set; }


        /// <summary>
        /// 微信发货信息录入（按需开通，并不是都需要）
        /// </summary>
        public bool WxOrderUpload { get; set; }

        /// <summary>
        /// 是否不支持退款退货
        /// </summary>
        public bool NotReFund { get; set; }

        /// <summary>
        /// 不支持退款退货 说明
        /// </summary>
        public string NotReFundTips { get; set; }

        public MallConfig()
        {
            ProductMoney = 1.00M;
            ProductBonus = 100;
            IsProductChangeOnSale = true;
            IsAllowOfflineReturn = true;
        }
    }
}
