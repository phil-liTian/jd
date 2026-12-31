using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 导出类型
    /// </summary>
    public enum DownLoadType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 订单列表|1
        /// </summary>
        [Description("订单列表")]
        OrderList = 1,

        /// <summary>
        /// 对账单|2
        /// </summary>
        [Description("对账单")]
        AccountStatement = 2,

        /// <summary>
        /// 退单列表|3
        /// </summary>
        [Description("退单列表")]
        ReturnOrderList = 3,

        /// <summary>
        /// 集团订单列表|4
        /// </summary>
        [Description("集团订单列表")]
        GroupOrderList = 4,

        /// <summary>
        /// 集团退单列表|5
        /// </summary>
        [Description("集团退单列表")]
        GroupReturnOrderList = 5,

        /// <summary>
        /// 商户列表导出|6
        /// </summary>
        [Description("商户列表")]
        ShopList = 6,

        /// <summary>
        /// 拼团订单导出 | 7
        /// </summary>
        [Description("拼团订单导出")]
        GOrderList = 7,

        /// <summary>
        /// 提货券列表导出
        /// </summary>
        [Description("提货券列表")]
        OrderDeliveryCoupon = 10,


        /// <summary>
        /// 分销订单导出 | 21
        /// </summary>
        [Description("分销订单导出")]
        DisOrderList = 21,

        /// <summary>
        /// 分销员导出 | 22
        /// </summary>
        [Description("分销员导出")]
        DistributerList = 22,

        /// <summary>
        /// 分销用户导出 | 23
        /// </summary>
        [Description("分销用户导出")]
        DisCustomerList = 23,

        /// <summary>
        /// 订单统计导出
        /// </summary>
        [Description("订单统计导出")]
        OrderStatistics = 30,

        /// <summary>
        /// 流水单|31
        /// </summary>
        [Description("流水单导出")]
        Daybook = 31,

        /// <summary>
        /// 商品列表|40
        /// </summary>
        [Description("商品列表")]
        ProductList = 40,

        /// <summary>
        /// 订单交易趋势导出
        /// </summary>
        [Description("订单交易趋势导出")]
        MallTradeReport = 50,


        /// <summary>
        /// 营销活动[优惠券]
        /// </summary>
        [Description("营销活动[优惠券]")]
        CouponList = 60,

        /// <summary>
        /// 营销活动[秒杀]
        /// </summary>
        [Description("营销活动[秒杀]")]
        SeckillList = 70,

        /// <summary>
        /// 营销活动[满减]
        /// </summary>
        [Description("营销活动[满减]")]
        MoneyOffList = 80,

        /// <summary>
        /// 营销活动[补差]
        /// </summary>
        [Description("营销活动[补差]")]
        SCList = 90,

        /// <summary>
        /// 营销活动[团购]
        /// </summary>
        [Description("营销活动[团购]")]
        GroupList = 100,

        /// <summary>
        /// 营销活动[分销]
        /// </summary>
        [Description("营销活动[分销]")]
        DistributionList = 110,

        /// <summary>
        /// 营销活动[勋章]
        /// </summary>
        [Description("营销活动[勋章]")]
        MedalList = 120,
        /// <summary>
        /// 营销活动[勋章]
        /// </summary>
        [Description("营销活动[会员权益]")]
        MemberPromotionList = 121,

        /// <summary>
        /// 营销活动[积分抵现]
        /// </summary>
        [Description("营销活动[积分抵现]")]
        PointsCashList = 130,

        /// <summary>
        /// 店铺管理权限
        /// </summary>
        [Description("店铺管理权限")]
        MPAuthManage = 140,

        /// <summary>
        /// 邀请好友开卡记录
        /// </summary>
        [Description("邀请好友开卡记录")]
        InviteRecord = 150,

        /// <summary>
        /// 定制单
        /// </summary>
        [Description("定制单")]
        CustomOrder = 160,

        /// <summary>
        /// 寄存单记录
        /// </summary>
        [Description("寄存单")]
        WineCellar = 161,

        /// <summary>
        /// 定制单发货
        /// </summary>
        [Description("定制单发货")]
        CustomOrderSend = 162,

        /// 批量下单导入记录
        /// </summary>
        [Description("批量下单")]
        BatchOrderList = 163,

        /// <summary>
        /// 批量下单导入记录
        /// </summary>
        [Description("批量下单导入记录")]
        BatchOrderImport = 165,

        /// <summary>
        /// 三五好友酒局记录
        /// </summary>
        [Description("三五好友酒局记录")]
        WineActivity = 220,

        /// <summary>
        /// 敬酒送祝福记录
        /// </summary>
        [Description("敬酒送祝福记录")]
        WineBlessActivity = 221,

        /// <summary>
        /// 品鉴会酒局记录
        /// </summary>
        [Description("品鉴会酒局申请记录")]
        TastingActivity = 222,

        /// <summary>
        /// 品鉴会活动
        /// </summary>
        [Description("品鉴会活动")]
        TastingActConfig = 223,

        /// <summary>
        /// 品鉴会申请表
        /// </summary>
        [Description("品鉴会申请表")]
        WineTasteActivity = 224,


        /// <summary>
        /// 送酒拉新活动
        /// </summary>
        [Description("送酒拉新活动")]
        StaffActivity = 225,

        /// <summary>
        /// 西瓜券导出
        /// </summary>
        [Description("西瓜券导出")]
        XGCoupon = 300,

        /// <summary>
        /// 抖音券明细导出
        /// </summary>
        [Description("抖音券明细导出")]
        CouponDetailForDouyin = 310,
    }

    /// <summary>
    /// 导出状态
    /// </summary>
    public enum DownLoadStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 导出中
        /// </summary>
        [Description("导出中")]
        ExportIn = 2,

        /// <summary>
        /// 导出成功
        /// </summary>
        [Description("导出成功")]
        ExportSuccess = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("导出失败")]
        Failure = 4,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Expired = 5,


    }
}
