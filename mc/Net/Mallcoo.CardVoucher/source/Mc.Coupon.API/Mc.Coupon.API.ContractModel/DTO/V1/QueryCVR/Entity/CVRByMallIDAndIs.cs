using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR
{
    /// <summary>
    /// 通过商场ID+券模板ID查询券模板接口 实体
    /// </summary>
    public class CVRByMallIDAndIDs
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 内容描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 使用时段
        /// </summary>
        public string PartTime { get; set; }

        /// <summary>
        /// 商家电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        ///  适用商户
        /// </summary>
        public Dictionary<string, string> shoplistdic { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }


        /// <summary>
        /// 券种类
        /// </summary>
        public CardVoucherType Type { get; set; }


        /// <summary>
        /// 口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }


        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }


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
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }
    }
}
