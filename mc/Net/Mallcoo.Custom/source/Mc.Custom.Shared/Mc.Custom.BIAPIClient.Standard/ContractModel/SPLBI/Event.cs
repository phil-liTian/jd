using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.BIAPIClient.ContractModel.SPLBI
{
    /// <summary>
    /// BI事件数据
    /// </summary>
    public abstract class Event
    {
        /// <summary>
        /// 猫酷项目ID
        /// </summary>
        public long projectid { get; set; }
        /// <summary>
        /// 事件唯一标识符
        /// </summary>
        public string unique_id { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public string time => _time.ToString("yyyy-MM-dd HH:mm:ss");
        /// <summary>
        /// 事件时间
        /// </summary>
        private DateTime _time;
        /// <summary>
        /// 设置事件时间
        /// </summary>
        /// <param name="time"></param>
        public void SetTime(DateTime time) => _time = time;
        /// <summary>
        /// 获取事件时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetTime() => _time;
        /// <summary>
        /// 数据来源
        /// </summary>
        public string sys_source_code { get; set; }

        /// <summary>
        /// 事件类型
        /// </summary>
        /// <returns></returns>
        public abstract string CategoryType();

        /// <summary>
        /// 构建默认唯一ID
        /// </summary>
        /// <returns></returns>
        public abstract string BuildDefaultUniqueId();

        /// <summary>
        /// 获取UniqueId
        /// </summary>
        /// <returns></returns>
        public virtual string GetUniqueId()
        {
            if (string.IsNullOrWhiteSpace(unique_id))
            {
                unique_id = BuildDefaultUniqueId();
            }
            return unique_id;
        }
    }

    /// <summary>
    /// BI事件数据
    /// </summary>
    public abstract class EventWithUUID : Event
    {
        /// <summary>
        /// 用户标识码 格式：${供应商代码}_${用户唯一识别码}
        /// </summary>
        public string uuid { get; set; }
    }
    /// <summary>
    /// BI事件数据
    /// </summary>
    public abstract class EventWithUser : EventWithUUID
    {

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string membership_id { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string mobile_number { get; set; }
    }
    /// <summary>
    /// BI事件数据
    /// </summary>
    public abstract class EventWithUserPlate : EventWithUser
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string plate_number { get; set; }

    }

    #region 1.0事件
    /// <summary>
    /// 代客泊车
    /// </summary>
    public class ValetParkingEvent : EventWithUserPlate
    {
        /// <inheritdoc/>
        public override string CategoryType() => "10019";
        /// <inheritdoc/>
        public override string BuildDefaultUniqueId()
        {
            return order_number;
        }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string membership_tier { get; set; }
        /// <summary>
        /// 等级减免
        /// </summary>
        public string grade_jm_hours { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? parking_out_time { get; set; }
        /// <summary>
        /// 泊车时长
        /// </summary>
        public double duration { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public decimal amount_payable { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public decimal paid_amount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal discount_amount { get; set; }
        /// <summary>
        /// 会员券权益对象
        /// </summary>
        public object member_park_coupon { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string order_number { get; set; }
        /// <summary>
        /// 服务站名称
        /// </summary>
        public string service_station { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        public string car_model { get; set; }
        /// <summary>
        /// 车辆品牌
        /// </summary>
        public string car_brand { get; set; }
        /// <summary>
        /// 停放位置
        /// </summary>
        public string parking_position { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string user_name { get; set; }
        /// <summary>
        /// 账户余额
        /// </summary>
        public decimal balance { get; set; }
        /// <summary>
        /// 订购增值服务
        /// </summary>
        public string add_on_service { get; set; }
        /// <summary>
        /// 增值服务订单价格
        /// </summary>
        public decimal add_on_service_price { get; set; }
        /// <summary>
        /// 一键泊车时间
        /// </summary>
        public DateTime? one_click_parking_time { get; set; }
        /// <summary>
        /// 开始泊车时间
        /// </summary>
        public DateTime? parking_start_time { get; set; }
        /// <summary>
        /// 取车时间
        /// </summary>
        public DateTime? pickup_time { get; set; }
        /// <summary>
        /// 确认送车时间
        /// </summary>
        public DateTime? confirm_time { get; set; }
        /// <summary>
        /// 泊车时间
        /// </summary>
        public DateTime? parking_time { get; set; }
        /// <summary>
        /// 泊车司机
        /// </summary>
        public string parking_driver { get; set; }
        /// <summary>
        /// 送车司机
        /// </summary>
        public string delivery_driver { get; set; }
        /// <summary>
        /// 减免小时
        /// </summary>
        public decimal free_hours { get; set; }
        /// <summary>
        /// 减免备注
        /// </summary>
        public string free_remark { get; set; }
        /// <summary>
        /// 合作公司
        /// </summary>
        public string cooperative { get; set; }
    }
    #endregion
    #region 2.0事件
    /// <summary>
    /// 泊车入位
    /// </summary>
    public class ParkingInEven : EventWithUserPlate
    {
        /// <inheritdoc/>
        public override string CategoryType() => "10028";
        /// <inheritdoc/>
        public override string BuildDefaultUniqueId()
        {
            return order_number;
        }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string membership_tier { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string order_number { get; set; }
        /// <summary>
        /// 服务站名称
        /// </summary>
        public string service_station { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        public string car_model { get; set; }
        /// <summary>
        /// 泊车时间
        /// </summary>
        public DateTime? parking_time { get; set; }
    }
    #endregion
}
