using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WuYue.BI.Api.Util
{
    public enum PermissionList
    {
        /// <summary>
        /// 固定临停收入统计-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueStatistics_Show")]
        WuYueParkBI_RevenueStatistics_Show,
        /// <summary>
        /// 固定临停收入统计-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueStatistics_Export")]
        WuYueParkBI_RevenueStatistics_Export,
        /// <summary>
        /// 各商场固定临停收入统计-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueStatisticsByMall_Show")]
        WuYueParkBI_RevenueStatisticsByMall_Show,
        /// <summary>
        /// 各商场固定临停收入统计-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueStatisticsByMall_Export")]
        WuYueParkBI_RevenueStatisticsByMall_Export,
        /// <summary>
        /// 临停收入结构占比统计-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueStructure_Show")]
        WuYueParkBI_RevenueStructure_Show,
        /// <summary>
        /// 临停收入结构占比统计-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueStructure_Export")]
        WuYueParkBI_RevenueStructure_Export,
        /// <summary>
        /// 各商场临停收入结构占比统计-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueStructureByMall_Show")]
        WuYueParkBI_RevenueStructureByMall_Show,
        /// <summary>
        /// 各商场临停收入结构占比统计-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueStructureByMall_Export")]
        WuYueParkBI_RevenueStructureByMall_Export,
        /// <summary>
        /// 线上线下收入-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueOnlineAndOffline_Show")]
        WuYueParkBI_RevenueOnlineAndOffline_Show,
        /// <summary>
        /// 线上线下收入-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueOnlineAndOffline_Export")]
        WuYueParkBI_RevenueOnlineAndOffline_Export,
        /// <summary>
        /// 各商场线上线下收入-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueOnlineAndOfflineByMall_Show")]
        WuYueParkBI_RevenueOnlineAndOfflineByMall_Show,
        /// <summary>
        /// 各商场线上线下收入-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueOnlineAndOfflineByMall_Export")]
        WuYueParkBI_RevenueOnlineAndOfflineByMall_Export,


        /// <summary>
        /// 指标统计-显示
        /// </summary>
        [Description("WuYueParkBI_IndicatorStatistics_Show")]
        WuYueParkBI_IndicatorStatistics_Show,
        /// <summary>
        /// 指标统计-导出
        /// </summary>
        [Description("WuYueParkBI_IndicatorStatistics_Export")]
        WuYueParkBI_IndicatorStatistics_Export,
        /// <summary>
        /// 临停收入日报-显示
        /// </summary>
        [Description("WuYueParkBI_BIReportDayTemporary_Show")]
        WuYueParkBI_BIReportDayTemporary_Show,
        /// <summary>
        /// 临停收入日报-导出
        /// </summary>
        [Description("WuYueParkBI_BIReportDayTemporary_Export")]
        WuYueParkBI_BIReportDayTemporary_Export,
        /// <summary>
        /// 临停收入月报-显示
        /// </summary>
        [Description("WuYueParkBI_BIReportMonthTemporary_Show")]
        WuYueParkBI_BIReportMonthTemporary_Show,
        /// <summary>
        /// 临停收入月报-导出
        /// </summary>
        [Description("WuYueParkBI_BIReportMonthTemporary_Export")]
        WuYueParkBI_BIReportMonthTemporary_Export,

        /// <summary>
        /// 固定收入日报-显示
        /// </summary>
        [Description("WuYueParkBI_BIReportDayStable_Show")]
        WuYueParkBI_BIReportDayStable_Show,
        /// <summary>
        /// 固定收入日报-导出
        /// </summary>
        [Description("WuYueParkBI_BIReportDayStable_Export")]
        WuYueParkBI_BIReportDayStable_Export,
        /// <summary>
        /// 固定收入月报-显示
        /// </summary>
        [Description("WuYueParkBI_BIReportMonthStable_Show")]
        WuYueParkBI_BIReportMonthStable_Show,
        /// <summary>
        /// 固定收入月报-导出
        /// </summary>
        [Description("WuYueParkBI_BIReportMonthStable_Export")]
        WuYueParkBI_BIReportMonthStable_Export,

        /// <summary>
        /// 停车时长-显示
        /// </summary>
        [Description("WuYueParkBI_BIParkingTime_Show")]
        WuYueParkBI_BIParkingTime_Show,
        /// <summary>
        /// 停车时长-导出
        /// </summary>
        [Description("WuYueParkBI_BIParkingTime_Export")]
        WuYueParkBI_BIParkingTime_Export,
        /// <summary>
        /// 商场停车时长-显示
        /// </summary>
        [Description("WuYueParkBI_BIParkingTimeByMall_Show")]
        WuYueParkBI_BIParkingTimeByMall_Show,
        /// <summary>
        /// 商场停车时长-导出
        /// </summary>
        [Description("WuYueParkBI_BIParkingTimeByMall_Export")]
        WuYueParkBI_BIParkingTimeByMall_Export,
        /// <summary>
        /// 车流统计-显示
        /// </summary>
        [Description("WuYueParkBI_BIEntryLeave_Show")]
        WuYueParkBI_BIEntryLeave_Show,
        /// <summary>
        /// 车流统计-导出
        /// </summary>
        [Description("WuYueParkBI_BIEntryLeave_Export")]
        WuYueParkBI_BIEntryLeave_Export,
        /// <summary>
        /// 商场车流统计-显示
        /// </summary>
        [Description("WuYueParkBI_BIEntryLeaveByMall_Show")]
        WuYueParkBI_BIEntryLeaveByMall_Show,
        /// <summary>
        /// 商场车流统计-导出
        /// </summary>
        [Description("WuYueParkBI_BIEntryLeaveByMall_Export")]
        WuYueParkBI_BIEntryLeaveByMall_Export,
        /// <summary>
        /// 临停营收明细-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueTemporaryParking_Show")]
        WuYueParkBI_RevenueTemporaryParking_Show,
        /// <summary>
        /// 临停营收明细-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueTemporaryParking_Export")]
        WuYueParkBI_RevenueTemporaryParking_Export,

        /// <summary>
        /// 固定营收明细-显示
        /// </summary>
        [Description("WuYueParkBI_RevenueStableParking_Show")]
        WuYueParkBI_RevenueStableParking_Show,
        /// <summary>
        /// 固定营收明细-导出
        /// </summary>
        [Description("WuYueParkBI_RevenueStableParking_Export")]
        WuYueParkBI_RevenueStableParking_Export,

        /// <summary>
        /// 进出场明细-显示
        /// </summary>
        [Description("WuYueParkBI_EntryAndExitList_Show")]
        WuYueParkBI_EntryAndExitList_Show,
        /// <summary>
        /// 进出场明细-导出
        /// </summary>
        [Description("WuYueParkBI_EntryAndExitList_Export")]
        WuYueParkBI_EntryAndExitList_Export,
        /// <summary>
        /// 车牌修改记录-显示
        /// </summary>
        [Description("WuYueParkBI_CarNoCorrectList_Show")]
        WuYueParkBI_CarNoCorrectList_Show,
        /// <summary>
        /// 车牌修改记录-导出
        /// </summary>
        [Description("WuYueParkBI_CarNoCorrectList_Export")]
        WuYueParkBI_CarNoCorrectList_Export,
        /// <summary>
        /// 异常放行记录-显示
        /// </summary>
        [Description("WuYueParkBI_AbnormalReleaseList_Show")]
        WuYueParkBI_AbnormalReleaseList_Show,
        /// <summary>
        /// 异常放行记录-导出
        /// </summary>
        [Description("WuYueParkBI_AbnormalReleaseList_Export")]
        WuYueParkBI_AbnormalReleaseList_Export,
        /// <summary>
        /// 车场管理-列表
        /// </summary>
        [Description("WuYueParkBI_ParkList_List")]
        WuYueParkBI_ParkList_List,
        /// <summary>
        /// 车场管理-编辑
        /// </summary>
        [Description("WuYueParkBI_ParkList_Edit")]
        WuYueParkBI_ParkList_Edit,

        /// <summary>
        /// 车场缴费信息管理-列表
        /// </summary>
        [Description("WuYueParkBI_ParkingFeeInfo_List")]
        WuYueParkBI_ParkingFeeInfo_List,
        /// <summary>
        /// 车场缴费信息管理-编辑
        /// </summary>
        [Description("WuYueParkBI_ParkingFeeInfo_Edit")]
        WuYueParkBI_ParkingFeeInfo_Edit,

        /// <summary>
        /// 指标管理-列表
        /// </summary>
        [Description("WuYueParkBI_ParkTarget_List")]
        WuYueParkBI_ParkTarget_List,
        /// <summary>
        /// 指标管理-编辑
        /// </summary>
        [Description("WuYueParkBI_ParkTarget_Edit")]
        WuYueParkBI_ParkTarget_Edit,
        /// <summary>
        /// 车场分布-显示
        /// </summary>
        [Description("WuYueParkBI_ParkMap_Show")]
        WuYueParkBI_ParkMap_Show,
        /// <summary>
        /// 车场分布-导出
        /// </summary>
        [Description("WuYueParkBI_ParkMap_Export")]
        WuYueParkBI_ParkMap_Export,
    }
}