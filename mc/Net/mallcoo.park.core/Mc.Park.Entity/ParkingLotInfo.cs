using Mc.Park.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 支付宝停车场信息
    /// </summary>
    public class ParkingLotInfo
    {
        /// <summary>
        /// 城市编号（国家统一标准编码）
        /// </summary>
        public string city_id { get; set; }

        /// <summary>
        /// 设备商名称 
        /// </summary>
        public string equipment_name { get; set; }

        /// <summary>
        /// ISV停车场ID
        /// </summary>
        public string out_parking_id { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string parking_name { set; get; }

        /// <summary>
        /// 停车场地址
        /// </summary>
        public string parking_address { get; set; }

        /// <summary>
        /// 经度，最长15位字符(包括小数点)，注：高德坐标系
        /// </summary>
        public string longitude { get; set; }

        /// <summary>
        /// 纬度，最长15位字符(包括小数点)，注：高德坐标系
        /// </summary>
        public string latitude { get; set; }

        /// <summary>
        /// 停车场开始营业时间，格式 "HH:mm:ss" 
        /// </summary>
        public string parking_start_time { get; set; }

        /// <summary>
        /// 停车场结束营业时间，格式 "HH:mm:ss" 
        /// </summary>
        public string parking_end_time { get; set; }

        /// <summary>
        /// 停车位数目 
        /// </summary>
        public string parking_number { get; set; }

        /// <summary>
        /// 停车场类型
        /// </summary>
        public ParkingLotType parking_lot_type { get; set; }

        /// <summary>
        /// 停车场类型(1为地面，2为地下，3为路边)（多个类型，中间用,隔开）
        /// </summary>
        public string parking_type { get; set; }

        /// <summary>
        /// 缴费模式
        /// </summary>
        public PaymentMode payment_mode { get; set; }

        /// <summary>
        /// 支付方式（1为支付宝在线缴费，2为支付宝代扣缴费，3当面付)，如支持多种方式以','进行间隔)
        /// </summary>
        public string pay_type { get; set; }

        /// <summary>
        /// 商圈id
        /// </summary>
        public string shopingmall_id { get; set; }

        /// <summary>
        /// 收费说明
        /// </summary>
        public string parking_fee_description { get; set; }

        /// <summary>
        /// 停车场联系人
        /// </summary>
        public string contact_name { get; set; }

        /// <summary>
        /// 停车场联系人手机
        /// </summary>
        public string contact_mobile { get; set; }

        /// <summary>
        /// 停车场联系人座机 
        /// </summary>
        public string contact_tel { get; set; }

        /// <summary>
        /// 停车场联系人邮箱
        /// </summary>
        public string contact_email { get; set; }

        /// <summary>
        /// 停车场联系人微信
        /// </summary>
        public string contact_weixin { get; set; }

        /// <summary>
        /// 停车场联系人支付宝账户
        /// </summary>
        public string contact_alipay { get; set; }

        /// <summary>
        /// 用户支付未离场的超时时间(以分钟为单位) 
        /// </summary>
        public string time_out { get; set; }
    }

    //add by wulefu 20180201
    public class ParkingLotInfo2018
    {
        /// <summary>
        /// ISV停车场ID 必选
        /// </summary>
        public string out_parking_id { get; set; }

        /// <summary>
        /// 停车场地址 必选
        /// </summary>
        public string parking_address { get; set; }

        /// <summary>
        /// 停车场类型 必选
        /// </summary> 
        public ParkingLotType parking_lot_type { get; set; }

        /// <summary>
        /// 高德地图唯一标识 必选
        /// </summary>
        public string parking_poiid { set; get; }

        /// <summary>
        /// 停车场客服电话 必选
        /// </summary>
        public string parking_mobile { set; get; }

        /// <summary>
        /// 支付方式（1为支付宝在线缴费，2为支付宝代扣缴费，3当面付)，如支持多种方式以','进行间隔) 必选
        /// </summary>
        public string pay_type { get; set; }

        /// <summary>
        /// 商圈id 可选
        /// </summary>
        public string shopingmall_id { get; set; }

        /// <summary>
        /// 收费说明
        /// </summary>
        public string parking_fee_description { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string parking_name { set; get; }
        
        /// <summary>
        /// 用户支付未离场的超时时间(以分钟为单位) 
        /// </summary>
        public string time_out { get; set; }

        /// <summary>
        /// 收款方ID（2088开头的16位纯数字），由停车场收款的业主方提供给ISV，该字段暂用于机具和物料申领
        /// </summary>
        public string mchnt_id { get; set; }
    }

    /// <summary>
    /// 查询
    /// </summary>
    public class ParkingLotInfoQuery
    {

        /// <summary>
        /// 支付宝停车平台ID，由支付宝定义的该停车场标识，系统唯一, parking_id和out_parking_id不能同时为空
        /// </summary>
        public string parking_id { get; set; }

        /// <summary>
        /// ISV停车场ID 必选
        /// </summary>
        public string out_parking_id { get; set; }

    }

}
