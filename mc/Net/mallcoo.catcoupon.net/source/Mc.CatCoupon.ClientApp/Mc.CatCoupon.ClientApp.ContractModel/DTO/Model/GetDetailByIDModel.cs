using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ClientApp.ContractModel.DTO
{
    public class GetDetailByIDModel
    {
        public long ID { get; set; }

        public int TypeID { get; set; }

        public string TypeName { get; set; }

        public string Subtitle { get; set; }

        public string Name { get; set; }

        /// <summary>
        /// 有效期描述
        /// </summary>
        public string ValidityPeriod { get; set; }

        /// <summary>
        /// 有效期开始时间描述
        /// </summary>
        public string ValidityPeriodStart { get; set; }

        /// <summary>
        /// 有效期截止时间描述
        /// </summary>
        public string ValidityPeriodEnd { get; set; }

        public string OverdueTime { get; set; }

        public string Desc { get; set; }

        public string PartTime { get; set; }

        /// <summary>
        /// 场次信息【场次券专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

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
        public List<DailyPartTime> DPTList { get; set; }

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
        public string imgUrl { get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        public long cvrID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string OperatorTime { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 商户列表
        /// </summary>
        public string[] ShopListDic { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        /// 券码展示类型
        /// </summary>
        public int ShowType { get; set; }

        #region 券适用业务
        /// <summary>
        /// 是否全部业务都支持（true：全部业务都支持核销）
        /// </summary>
        public bool IsAllApplyBusiness { get; set; }

        /// <summary>
        /// 支持核销的业务渠道集合
        /// </summary>
        public List<CouponChangeChannelV2> ApplyChannelList { get; set; }
        #endregion

    }

    //
    // 摘要:
    //     每日可用时段
    public class DailyPartTime
    {
        //
        // 摘要:
        //     星期(存储：1 [代表周一]，2 [代表周二]...)
        public int Week { get; set; }
        //
        // 摘要:
        //     适用时段[开始]
        public TimeSpan TimeBegin { get; set; }
        //
        // 摘要:
        //     适用时段[结束]
        public TimeSpan TimeEnd { get; set; }
    }
}
