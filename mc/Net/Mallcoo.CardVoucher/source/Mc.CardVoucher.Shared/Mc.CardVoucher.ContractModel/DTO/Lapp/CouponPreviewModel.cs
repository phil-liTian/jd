using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO
{
    /// <summary>
    /// “券模板管理”的卡券预览实体
    /// </summary>
    public class CouponPreviewModel
    {
        public long ID { get; set; }

        public int TypeID { get; set; }

        public string TypeName { get; set; }

        public string Subtitle { get; set; }

        public string Name { get; set; }

        public string ValidityPeriod { get; set; }

        public string OverdueTime { get; set; }

        public string Desc { get; set; }

        public string PartTime { get; set; }
        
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
        /// 兑换说明
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明
        /// </summary>
        public string YouHuiInfo { get; set; }

        #region 券有效期

        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }
        #endregion

        #region 相对有效期【多少天】【IndateType.RelativeDays】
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
        #endregion

        #region 相对有效期【年、月、周】【IndateType.RelativeCycle】
        /// <summary>
        /// 相对有效期周期类别
        /// </summary>
        public DateCycleType DateCycleType { get; set; }
        #endregion

        #endregion

        #region 停车券专用字段

        /// <summary>
        /// 抵用金额(元)
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)
        /// </summary>
        public long InsteadTime { get; set; }

        #endregion

        //
        // 摘要:
        //     适用时段[开始]
        public TimeSpan[] TimeBegin { get; set; }
        //
        // 摘要:
        //     适用时段[结束]
        public TimeSpan[] TimeEnd { get; set; }
        //
        // 摘要:
        //     星期(存储：1 [代表周一]，2 [代表周二]...)
        public int[] Week { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<Entity.DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        public string ConsumerHotline { get; set; }

        public string UseDesc { get; set; }

        /// <summary>
        /// 使用状态（单券状态）1:已使用 2:已过期 3:未使用
        /// </summary>
        public int UseState { get; set; }

        public bool IsPwdForVerify { get; set; }

        public string VCode { get; set; }

        /// <summary>
        /// 保存分割的码
        /// </summary>
        public string SplitVCode { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 二维码or条形码地址
        /// </summary>
        public string ImgUrl { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long CvrID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string OperatorTime { get; set; }

        /// <summary>
        /// 商户列表
        /// </summary>
        public string[] ShopListDic { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string ExpDate { get; set; }

        /// <summary>
        /// 券码展示
        /// </summary>
        public int ShowType { get; set; }
    }
}
