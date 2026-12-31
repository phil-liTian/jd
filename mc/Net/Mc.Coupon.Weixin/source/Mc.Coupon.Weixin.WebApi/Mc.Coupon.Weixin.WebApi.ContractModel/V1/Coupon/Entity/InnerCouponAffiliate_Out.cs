using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 发券返回 内部接口（券附属券规则信息表）
    /// </summary>
    public class InnerCouponAffiliate_Out
    {
        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double? SingleCosts { get; set; }

        /// <summary>
        /// 卡券颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImage { get; set; }

        /// <summary>
        /// 图文介绍
        /// </summary>
        public List<GraphicDesc> GraphicDescList { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        #region 券有效期

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType? IndateType { get; set; }

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime? FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime? FixedDateEnd { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 用户是否可以分享领券链接
        /// </summary>
        public bool? IsShareLQLink { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType? Verification { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        // <summary>
        /// 参与商场ID集合（核销商场）
        /// </summary>
        public List<long> JoinMallIDList { get; set; }
        /// <summary>
        /// 是否开启口令验证[如果启用了微信券体系，没有此选项]
        /// </summary>
        public bool? IsPwdForVerify { get; set; }

        /// <summary>
        /// 券使用方式提示
        /// </summary>
        public string OperationTips { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }


        /// <summary>
        /// 兑换说明
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string YouHuiInfo { get; set; }

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double? Subsidy { get; set; }

        /// <summary>
        /// 展示类型
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        #region 券适用业务
        /// <summary>
        /// 是否全部业务都支持（true：全部业务都支持核销）
        /// </summary>
        public bool? IsAllApplyBusiness { get; set; }

        /// <summary>
        /// 支持核销的业务渠道集合
        /// </summary>
        public List<CouponChangeChannelV2> ApplyChannelList { get; set; }
        #endregion


        /// <summary>
        /// 券使用按钮
        /// </summary>
        public UseButton UseButton { get; set; }

        #region 备用字段

        /// <summary>
        /// 备用字段1
        /// </summary>
        public RemarkNode Remark1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public RemarkNode Remark2 { get; set; }

        /// <summary>
        /// 备用字段3
        /// </summary>
        public RemarkNode Remark3 { get; set; }

        /// <summary>
        /// 备用字段4
        /// </summary>
        public RemarkNode Remark4 { get; set; }

        /// <summary>
        /// 备用字段5
        /// </summary>
        public RemarkNode Remark5 { get; set; }

        /// <summary>
        /// 备用字段6
        /// </summary>
        public RemarkNode Remark6 { get; set; }

        /// <summary>
        /// 备用字段7
        /// </summary>
        public RemarkNode Remark7 { get; set; }

        /// <summary>
        /// 备用字段8
        /// </summary>
        public RemarkNode Remark8 { get; set; }

        /// <summary>
        /// 备用字段9
        /// </summary>
        public RemarkNode Remark9 { get; set; }

        /// <summary>
        /// 备用字段10
        /// </summary>
        public RemarkNode Remark10 { get; set; }

        #endregion
    }
}