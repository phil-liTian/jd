using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V4Coupon = Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V4.Coupon;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过券码获取该券的详细信息
    /// </summary>
    public class GetByVCodeModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券标题（名称）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用状态（单券状态）
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string Desc { get; set; }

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

        #region 停车券专用
        /// <summary>
        /// 抵用金额(元)【停车券专用】
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)【停车券专用】
        /// </summary>
        public long InsteadTime { get; set; }
        #endregion

        /// <summary>
        /// 兑换说明【兑换券专用】
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明【优惠券专用】
        /// </summary>
        public string YouHuiInfo { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 每周可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 使用时间（只有券使用状态为已使用时，才会出现）
        /// </summary>
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 核销方（2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 参与商场集合（核销商场）
        /// </summary>
        public List<V4Coupon.JoinMall> JoinMallList { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<V4Coupon.JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 是否开启口令验证[仅做展示用，开放平台暂不支持口令核销]
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 展示类型（1：二维码，2：条形码，3：第三方条形码）
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 操作提示
        /// </summary>
        public string OperationTips { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 单张补贴[元]【优惠券专用】
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 单张成本[元]【优惠券专用】
        /// </summary>
        public double SingleCosts { get; set; }
    }
}
