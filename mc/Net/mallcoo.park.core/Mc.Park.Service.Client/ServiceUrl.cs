using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Service.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class ServiceUrl
    {
        /// <summary>
        /// 车场列表
        /// </summary>
        internal const string ParkList = "Park/List";

        /// <summary>
        /// 车场详情
        /// </summary>
        internal const string ParkDetail = "Park/Detail";

        /// <summary>
        /// 寻车地址
        /// </summary>
        internal const string FindCar = "Park/FindCar";

        /// <summary>
        /// 获取车场空余车位数
        /// </summary>
        internal const string GetFreeSpaceNum = "Park/GetFreeSpaceNum";

        /// <summary>
        /// 获取停车费
        /// </summary>
        internal const string GetParkFee = "ParkFee/GetParkFee";

        /// <summary>
        /// 生成线下停车费订单
        /// </summary>
        internal const string SetParkFee = "ParkFee/SetParkFee";

        /// <summary>
        /// 支付停车费
        /// </summary>
        internal const string PayParkFee = "ParkFee/PayParkFee";

        /// <summary>
        /// 支付停车费回调
        /// </summary>
        internal const string PayParkFeeNotify = "ParkFee/PayParkFeeNotify";

        /// <summary>
        /// 获取支付订单列表
        /// </summary>
        internal const string OrderList = "ParkOrder/List"; 
        
        /// <summary>
        /// 获取订单列表
        /// </summary>
        internal const string OrderGetList = "ParkOrder/GetList";

        /// <summary>
        /// 获取停车费订单详情
        /// </summary>
        internal const string OrderDetail = "ParkOrder/Detail";

        /// <summary>
        /// 获取停车费订单详情
        /// </summary>
        internal const string OrderGetDetail = "ParkOrder/GetDetail";

        /// <summary>
        /// 设置用户权益（朝大领权益专用）
        /// </summary>
        internal const string SetUserRight = "ParkUser/SetUserRight";

        /// <summary>
        /// 获取用户权益 （朝大领权益专用）
        /// </summary>
        internal const string GetUserRight = "ParkUser/GetUserRight";

        /// <summary>
        /// 获取常用车牌
        /// </summary>
        internal const string GetPlateList = "ParkUser/GetCommonPlateList";

        /// <summary>
        /// 删除常用车牌
        /// </summary>
        internal const string DelPlateList = "ParkUser/DelCommonPlateList";

        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        internal const string GetParkUserByPlateNo = "ParkUser/GetParkUserByPlateNo";

        /// <summary>
        /// 获取停车券
        /// </summary>
        internal const string GetParkCoupon = "ParkDedu/GetParkCoupon";

        /// <summary>
        /// 获取会员权益
        /// </summary>
        internal const string GetMemberRight = "ParkDedu/GetMemberRight";

        /// <summary>
        /// 使用会员权益
        /// </summary>
        internal const string UseMemberRight = "ParkDedu/UseMemberRight";

        /// <summary>
        /// 抵扣回滚
        /// </summary>
        internal const string ParkDeduPreRollBack = "ParkDedu/ParkDeduPreRollBack";

        /// <summary>
        /// 获取停车费 （服务台）
        /// </summary>
        internal const string GetParkFeeBackStage = "ParkFee/GetParkFeeBackStage";

        /// <summary>
        /// 支付停车费 （服务台）
        /// </summary>
        internal const string PayParkFeeBackStage = "ParkFee/PayParkFeeBackStage";

        /// <summary>
        /// 发票申领
        /// </summary>
        internal const string Apply = "ParkInvoice/Apply";

        /// <summary>
        /// 发票列表
        /// </summary>
        internal const string List = "ParkInvoice/List";

        /// <summary>
        /// 发票详情
        /// </summary>
        internal const string Detail = "ParkInvoice/Detail";

        /// <summary>
        /// 订单同步至支付宝
        /// </summary>
        internal const string OrderSync = "Open/ParkFeeOrderSync";

        /// <summary>
        /// 订单同步至支付宝
        /// </summary>
        internal const string HandlePayOrderSync = "ParkFee/HandlePayOrderSync";

        /// <summary>        
        /// 根据用户和商场信息查询用户车牌绑定信息        
        /// </summary>        
        internal const string GetPlateNoByUID = "ParkUser/GetPlateNoByUID";

        /// <summary>        
        /// 通过商场ID和车牌号进行费用查询        
        /// </summary>        
        internal const string GetParkFeeV2 = "ParkFee/GetParkFeeV2";

        /// <summary>        
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息        
        /// </summary>        
        internal const string GetOrderList = "ParkOrder/GetOrderList"; 
        
        /// <summary>        
        /// 车牌订单查询，按车牌查询一段时间内的缴费记录，需要提供该订单的全量信息        
        /// </summary>        
        internal const string GetOrderListByTime = "ParkOrder/GetOrderListByTime";

        /// <summary>        
        /// 日志查询接口，针对某笔订单查询缴费日志        
        /// </summary>        
        internal const string GetOrderLogList = "ParkOrder/GetOrderLogList";

        /// <summary>       
        /// 查询订单详情       
        /// </summary>        
        internal const string GetOrderDetail = "ParkOrder/GetOrderDetail";

        /// <summary>        
        /// 查询下载列表        
        /// </summary>        
        internal const string GetExportTaskList = "Park/GetExportTaskList";
        
        /// <summary>        
        /// 添加       
        /// </summary>        
        internal const string ExportAdd = "ExportTask/ExportAdd";

        /// <summary>        
        /// 重试     
        /// </summary>        
        internal const string ExportById = "ExportTask/ExportById";

        /// <summary>        
        /// 立减优惠规则发放        
        /// </summary>        
        internal const string GrantReduction = "DiscountManage/GrantReduction";

        /// <summary>        
        /// 绑定车辆        
        /// </summary>        
        internal const string BindCar = "BindCar/BindCar";

        /// <summary>        
        /// 解绑车辆        
        /// </summary>        
        internal const string UnBindCar = "BindCar/UnBindCar";
    }
}
