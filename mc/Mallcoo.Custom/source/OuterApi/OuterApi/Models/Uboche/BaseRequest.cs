using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.Uboche
{
    /// <summary>
    /// 悠泊
    /// </summary>
    public class BaseRequest : RequestModel
    {
        public string status_data { get; set; }
    }

    public class RequestStatusData
    {
        /// <summary>
        /// 车辆当前的状态
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 唯一订单id
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string event_time { get; set; }
        /// <summary>
        /// 泊车数据id
        /// </summary>
        public string parking_id { get; set; }
        /// <summary>
        /// 客户数据
        /// </summary>
        public UbocheUser user { get; set; }
        /// <summary>
        /// 司机信息
        /// </summary>
        public UbocheDriver driver { get; set; }
        /// <summary>
        /// 车辆照片
        /// </summary>
        public List<string> car_images { get; set; }
        /// <summary>
        /// 车位号
        /// </summary>
        public string parking_location { get; set; }
        /// <summary>
        /// 账单信息
        /// </summary>
        public UbocheParkingBillInfo parking_bill_info { get; set; }
        /// <summary>
        /// 车辆信息
        /// </summary>
        public UbocheCar car { get; set; }

        #region 定制字段-文档未包含
        /// <summary>
        /// 服务站名称
        /// </summary>
        public string station_name { get; set; }
        /// <summary>
        /// 泊车司机
        /// </summary>
        public UbocheDriver parking_driver { get; set; }
        /// <summary>
        /// 送车司机
        /// </summary>
        public UbocheDriver delivery_driver { get; set; }
        /// <summary>
        /// 状态变更时间记录
        /// </summary>
        public List<UbocheStatusLog> status_log { get; set; }
        /// <summary>
        /// 订购增值服务
        /// </summary>
        public List<UbocheAddOnServiceOrder> add_on_service_order { get; set; }
        #endregion
    }

    /// <summary>
    /// 客户数据
    /// </summary>
    public class UbocheUser
    {
        /// <summary>
        /// 客户的id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 客户姓名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 客户的手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 账户余额
        /// </summary>
        public decimal account_balance { get; set; }
    }
    /// <summary>
    /// 司机信息
    /// </summary>
    public class UbocheDriver
    {
        /// <summary>
        /// 司机id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 司机姓名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 司机手机
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 司机服务次数
        /// </summary>
        public int service_times { get; set; }
        /// <summary>
        /// 司机头像
        /// </summary>
        public string photo { get; set; }
    }
    /// <summary>
    /// 车辆信息
    /// </summary>
    public class UbocheCar
    {
        /// <summary>
        /// 车牌号码（大写）
        /// </summary>
        public string plate { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        public string car_style { get; set; }
    }
    /// <summary>
    /// 账单信息
    /// </summary>
    public class UbocheParkingBillInfo
    {
        /// <summary>
        /// 应付金额
        /// </summary>
        public decimal amounts_payable { get; set; }
        /// <summary>
        /// 总计费用（实付费用）
        /// </summary>
        public decimal total { get; set; }
        /// <summary>
        /// 服务费
        /// </summary>
        public decimal service_fee { get; set; }
        /// <summary>
        /// 泊车费用
        /// </summary>
        public decimal parking_fee { get; set; }
        /// <summary>
        /// 优惠了多少钱
        /// </summary>
        public decimal discounted { get; set; }
        /// <summary>
        /// 使用优惠信息
        /// </summary>
        public List<UbocheDiscountInfo> discount_info { get; set; }
    }
    /// <summary>
    /// 优惠信息
    /// </summary>
    public class UbocheDiscountInfo
    {
        /// <summary>
        /// 优惠项目
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 优惠详情
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// 优惠的价格
        /// </summary>
        public decimal money { get; set; }
    }

    public class UbocheStatusLog
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 事件创建时间
        /// </summary>
        public string created { get; set; }
    }
    public class UbocheAddOnServiceOrder
    {
        /// <summary>
        /// 增值服务订单价格
        /// </summary>
        public decimal order_price { get; set; }
    }
}