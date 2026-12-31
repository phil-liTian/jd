package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;
import java.util.ArrayList;

public class MQPayParkFeeRequest implements ICustomValidate {
    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallID;

    /// <summary>
    /// 车场名称
    /// </summary>
    public String ParkName;

    /// <summary>
    /// 车牌号
    /// </summary>
    public String PlateNo;

    /// <summary>
    /// 事件发生时间点
    /// </summary>
    public String Time;

    public LocalDateTime gettime() {
        return DateTimeUtil.getLocalDateTimeFromStr(Time.replace("T", " ").replace("+08:00", "").replaceAll("\\.\\d+", ""), "yyyy-MM-dd HH:mm:ss");
    }

    /// <summary>
    /// uid
    /// </summary>
    public Long UID;

    /// <summary>
    /// 订单费用
    /// </summary>
    public Double OrderPrice;

    /// <summary>
    /// 总免费金额
    /// </summary>
    public Double FreeAmount;

    /// <summary>
    /// 1|线上缴费，2|无感缴费
    /// </summary>
    public Integer Action;

    /// <summary>
    /// 订单编号
    /// </summary>
    public String OrderTradeNo;

    /// <summary>
    /// 入场时间
    /// </summary>
    public String InTime;

    public LocalDateTime getInTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(InTime.replace("T", " ").replace("+08:00", "").replaceAll("\\.\\d+", ""), "yyyy-MM-dd HH:mm:ss");
    }

    /// <summary>
    /// 停车时长
    /// </summary>
    public Integer ParkingMinutes;

    /// <summary>
    /// 无车牌号
    /// </summary>
    public String Barcode;
    /// <summary>
    /// 3|交易成功，4|交易失败
    /// </summary>
    public int ParkOrderStatus;

    /// <summary>
    /// 待支付|1, 已支付|2
    /// </summary>
    public int PayStatus;
    public Boolean IsTimeOutOrder;

    public Boolean isnewE() {
        if (baseNew()) {
            var tNo = PlateNo.toCharArray()[2] + "";
            ArrayList<String> ENO = new ArrayList<>() {{
                add("A");
                add("B");
                add("C");
                add("D");
                add("E");
                add("A");
            }};
            if (ENO.contains(tNo)) {
                return true;
            }
        }
        return false;
    }

    public Boolean baseNew() {
        return PlateNo.length() == 8;
    }

    @Override
    public String validate() {
        return null;
    }
}
