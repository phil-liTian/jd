using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Info;
using Mc.Gift.MP.ContractModel.Util;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class UpdateGiftRequest: BaseMallIDRequest
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 库存来源
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 库存来源
        /// </summary>
        public string GiftTypeName { get { return DataDict.GiftTypeDict[GiftType]; } }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 三方礼品名称
        /// </summary>
        public string CrmGiftName { get; set; }

        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否有缩略图
        /// </summary>
        public bool IsHaveThumbnail { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }

        /// <summary>
        /// 礼品说明
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 第三方礼品库存
        /// </summary>
        public int? ThirdStockCount { get; set; }

        /// <summary>
        /// 投放券数量
        /// </summary>
        public int CouponCount { get; set; }

        /// <summary>
        /// 每人兑换个数上限
        /// </summary>
        public int MaxChangeCount { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public GiftStatus Status { get; set; }
        /// <summary>
        /// 礼品分类id
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 礼品分类名称
        /// </summary>
        public string GiftCategoryName { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int OrderRank { get; set; }

        /// <summary>
        /// 是否需要对应会员等级的会员才能参与
        /// </summary>
        public bool? IsNeedCard { get; set; }

        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList { get; set; }

        /// <summary>
        /// 是否需要付费会员才能参与
        /// </summary>
        public bool IsNeedVIPCard { get; set; } = false;

        /// <summary>
        /// 上架时间
        /// </summary>
        public DateTime? OnlineTime { get; set; }

        /// <summary>
        /// 下架时间  
        /// </summary>
        public DateTime? OfflineTime { get; set; }
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

        /// <summary>
        /// 投放的卡券
        /// </summary>
        public VoucherCouponModel VoucherCoupon { get; set; }


        #region 2017年5月15日 新增
        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public DateTime? ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间  
        /// </summary>
        public DateTime? ExchangeEndTime { get; set; }

        /// <summary>
        /// 是否客服台礼品
        /// </summary>
        public bool IsMPGift { get; set; } = true;
        /// <summary>
        /// 兑换并核销
        /// </summary>
        public bool IsMPGiftUseNow { get; set; } = false;
        /// <summary>
        /// 仅作为客服台礼品
        /// </summary>
        public bool IsOnlyMPGift { get; set; } = false;

        /// <summary>
        /// 客服台价格
        /// </summary>
        public double MPPrice { get; set; }

        /// <summary>
        /// 兑换须知
        /// </summary>
        public string ExchangeDesc { get; set; }

        /// <summary>
        /// 是否启用高级限购设置
        /// </summary>
        public bool IsAdvancedRestriction { get; set; }

        /// <summary>
        /// 高级限购设置
        /// </summary>
        public AdvancedRestriction AdvancedRestriction { get; set; }

        /// <summary>
        /// 每周几开放购买(0不限制)
        /// </summary>
        public WeekRestriction WeekRestriction { get; set; } = WeekRestriction.NoLimit;
        #endregion

        #region 2017年8月15日 新增
        /// <summary>
        /// 市场价
        /// </summary>
        public double? MarketPrice { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        #endregion

        #region 2017年9月18日 新增
        /// <summary>
        /// 不在礼品列表展示
        /// </summary>
        public bool IsNotShowInGiftList { get; set; }
        #endregion

        #region 2018年3月22日新增 混合支付
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType PayType { get; set; } = GiftPayType.BonusPayment;

        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayTypeName { get { return DataDict.GiftPayTypeDict[PayType]; } }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }
        #endregion

        #region 2018年04月17日 新增
        /// <summary>
        /// 券类型
        /// </summary>
        public CouponType? CouponType { get; set; }
        #endregion

        #region 2018年7月12日 新增
        /// <summary>
        /// 是否显示领取地点
        /// </summary>
        public bool IsShowTakePlace { get; set; } = false;

        /// <summary>
        /// 领取地点
        /// </summary>
        public string TakePlace { get; set; }
        /// <summary>
        /// 用户提交订单时确认地址
        /// </summary>
        public bool IsNeedConfirmTakePlace { get; set; } = false;
        #endregion

        #region 物流方式 2018-08-20
        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;
        #endregion

        #region 2018-11-06 新增
        /// <summary>
        /// crm礼品补发券 1：不发  0：默认(发券)
        /// </summary>
        public int CRMGiftNoCoupon { get; set; } = 0;

        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContentModel ShareContent { get; set; }
        #endregion

        #region 2018年12月06日 新增C端是否在展示库存
        /// <summary>
        /// C端是否显示库存
        /// </summary>
        public bool IsNotShowSellStock { get; set; }
        #endregion

        #region 2018年5月30日 新增多图模式
        /// <summary>
        /// 图片列表
        /// </summary>
        public List<string> Photos { get; set; }
        /// <summary>
        /// 头图是否轮播
        /// </summary>
        public bool IsWheelPlanting { get; set; }
        /// <summary>
        /// 轮播频率
        /// </summary>
        public int WheelPlantingRate { get; set; }
        #endregion

        #region 2019年9月23日 新增会员优惠价
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenDiscount { get; set; } = false;

        /// <summary>
        /// 会员优惠价
        /// </summary>
        public List<DiscountPriceModel> DiscountPrices { get; set; }

        #endregion

        #region 多券兑换


        /// <summary>
        /// 投放的卡券
        /// </summary>
        public List<MutiVoucherCouponModel> VoucherCoupons { get; set; }
        #endregion

        #region 新人专享
        /// <summary>
        /// 是否新人礼品
        /// </summary>
        public bool IsNewPeopleGift { get; set; } = false;

        /// <summary>
        /// 新人礼规则
        /// </summary>
        public NewPeopleGiftRuleModel NewPeopleGiftRule { get; set; }

        #endregion

        #region 优惠核心
        /// <summary>
        /// 优惠核心模板ID
        /// </summary>
        public string DiscountCoreConfigInfoID { get; set; }
        /// <summary>
        /// 优惠核心ID
        /// </summary>
        public string DiscountCoreId { get; set; }
        /// <summary>
        /// 是否修改   0:没有修改，1：已修改
        /// </summary>
        public int IsDiscountUpdate { get; set; } = 0;
        #endregion

        #region  2021年0926 禅道9693  添加初次上架时间
        /// <summary>
        /// 初次上架时间
        /// </summary>
        public DateTime? FirstOnlineTime { get; set; }
        /// <summary>
        /// 是否是老数据
        /// </summary>
        public long IsOld { get; set; } = 0;
        #endregion

        #region 2022年6月26日  添加控制分享
        /// <summary>
        /// 是否可分享
        /// </summary>
        public bool IsShare { get; set; } = true;
        #endregion

        #region 2022年11月3日

        /// <summary>
        /// 库存限制
        /// </summary>
        public bool IsLimitStock { get;set; }
        /// <summary>
        /// 库存限制
        /// </summary>
        private LimitStockType _limitStockType;
        /// <summary>
        /// 库存限制
        /// </summary>
        public LimitStockType LimitStockType
        {
            get
            {
                if (IsLimitStock)
                {
                    // 这里可以添加额外的逻辑处理
                    return _limitStockType;
                }
                else {
                   return  LimitStockType.None;
                }
              
            }
            set
            {
                _limitStockType = value;
            }
        }

        /// <summary>
        /// 库存限制
        /// </summary>
        private int _LimitCount;
        /// <summary>
        /// 限制数量
        /// </summary>
        public int LimitCount
        {
            get
            {
                if (IsLimitStock)
                {
                    // 这里可以添加额外的逻辑处理
                    return _LimitCount;
                }
                else
                {
                    return 0;
                }

            }
            set
            {
                _LimitCount = value;
            }
        }
        #endregion

        #region 2023年6月5日 过期退和自动退
        /// <summary>
        /// 是否支付退款
        /// </summary>
        public bool IsRefund { get; set; } = false;
        /// <summary>
        /// 退款相关配置
        /// </summary>
        public RefundInfoModel RefundInfo { get; set; }
        #endregion

        #region 防刷  
        /// <summary>
        /// 是否需要验证码
        /// </summary>
        public bool IsCaptcha { get; set; } = false;
        #endregion

        #region 标签 行云【R2024032239311】
        /// <summary>
        /// 标签 
        /// </summary>
        public List<string> Labels { get; set; }
        #endregion
        #region 兑换方式
        public string ExchangeMethod { get; set; }
        #endregion
    }
}
