using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 导出任务类型
    /// </summary>
    [Description("导出任务类型")]
    public enum ExportTaskType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 券详细
        /// </summary>
        [Description("券详细")]
        CardVoucherInfoList = 1,
        
        /// <summary>
        /// 第三方券
        /// </summary>
        [Description("第三方券")]
        ThirdPartyVCode = 2,

        /// <summary>
        /// 渠道领取详细
        /// </summary>
        [Description("渠道领取详细")]
        VoucherChannelList = 3,

        /// <summary>
        /// 猫管家发券
        /// </summary>
        [Description("猫管家发券")]
        OfflineCouponList=5,

        /// <summary>
        /// 线下主动发券操作记录
        /// </summary>
        [Description("线下主动发券操作记录")]
        OfflineDeliveryList =6,

        /// <summary>
        /// 导出投放点数据
        /// </summary>
        [Description("导出投放点数据")]
        DeliveryPointList = 7,


        /// <summary>
        /// 导出PDF数据
        /// </summary>
        //[Description("导出PDF数据")]
        // PDFList = 8,

        /// <summary>
        /// 导出发券详情数据(MPPutInInfoTRuleInfo)
        /// </summary>
        [Description("导出发券详情数据")]
        MPPutInCouponList = 9,

        /// <summary>
        /// 导出猫管家发券列表
        /// </summary>
        [Description("猫管家发券列表")]
        CatSendVoucherList = 10,


        /// <summary>
        /// 导出券操作列表
        /// </summary>
        [Description("猫管家券操作列表")]
        OpRecordList = 11,


        /// <summary>
        /// 导出发券记录列表
        /// </summary>
        [Description("猫管家发券记录列表")]
        RecordList = 12,


        /// <summary>
        /// 撤销核销记录列表
        /// </summary>
        [Description("撤销核销记录列表")]
        CancelList = 13,

        /// <summary>
        /// 撤销核销记录列表
        /// </summary>
        [Description("券库存投放渠道记录列表")]
        PutInChannelList = 14,

        /// <summary>
        /// 券码导出-导出券码
        /// </summary>
        [Description("券码导出-纯券码")]
        CouponCodeExport_Code = 15,

        /// <summary>
        /// 券码导出-导出可扫码券码
        /// </summary>
        [Description("券码导出-可扫券码")]
        CouponCodeExport_ScanCode = 16,

        /// <summary>
        /// 券转赠记录列表
        /// </summary>
        [Description("券转赠记录列表")]
        CouponDonationList = 17,

        /// <summary>
        /// 猫管家券核销明细
        /// </summary>
        [Description("猫管家券核销明细")]
        McCardVoucherInfoList = 18,

        /// <summary>
        /// 券适用商户
        /// </summary>
        [Description("券适用商户")]
        JoinShopExport = 19,
    }
}
