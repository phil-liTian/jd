using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [获取券模板与对应投放库存信息接口]返回结果
    /// </summary>
    public class GetPutInCouponRuleManageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        #region 券投放信息

        /// <summary>
        /// 投放ID
        /// </summary>
        public string PICMID { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverGount { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量剩余（输入数字正整数）
        /// </summary>
        public int EDMaxGetOverplus { get; set; }

        #endregion

        #region 券模板信息

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券标题(名称)
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string CouponSubtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType CouponType { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 有效期是否为空[true:没有有效期;false:有有效期]
        /// </summary>
        [Obsolete("使用IndateType代替（老数据：IndateType.Empty）")]
        public bool IsEmptyValidityDate { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        [Obsolete("使用IndateType代替（老数据：true为IndateType.Fixed，false为IndateType.RelativeDays）")]
        public bool IsFixedDate { get; set; }

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }

        /// <summary>
        /// 延后生效天数
        /// </summary>
        public int DelayEffectiveDays { get; set; }

        /// <summary>
        /// 延后生效天数的时分秒
        /// </summary>
        public TimeSpan DelayEffectiveTime { get; set; }

        /// <summary>
        /// 有效天数
        /// </summary>
        public int EffectiveDays { get; set; }

        /// <summary>
        /// 有效天数的时分秒
        /// </summary>
        public TimeSpan EffectiveTime { get; set; }

        /// <summary>
        /// 相对有效期周期类别
        /// </summary>
        public DateCycleType DateCycleType { get; set; }

        /// <summary>
        /// 可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 是否开启口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 展示类型 二维码|1 条形码|2
        /// </summary>
        public CouponShowType ShowType { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 操作提示(例如：到店请主动出示券，由店员核销。)
        /// </summary>
        public string OperationTips { get; set; }

        /// <summary>
        /// 使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)
        /// </summary>
        public string UseDesc { get; set; }

        #endregion
    }
}
