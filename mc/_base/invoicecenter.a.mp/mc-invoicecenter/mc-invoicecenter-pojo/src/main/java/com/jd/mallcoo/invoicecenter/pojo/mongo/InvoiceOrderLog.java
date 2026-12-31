package com.jd.mallcoo.invoicecenter.pojo.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 17:23
 * @desc : 电子发票订单日志记录表
 */
@Document(collection = "InvoiceOrderLog")
public class InvoiceOrderLog extends AutoIncId {

    /**
     * 订单ID
     */
    @Field("OrderID")
    private long OrderID;

    /**
     * 项目ID
     */
    @Field("MallID")
    private long MallID;

    /**
     * 订单编号
     */
    @Field("OrderNo")
    private String OrderNo;

    /**
     * 订单创建时间
     */
    @Field("OrderTime")
    private LocalDateTime OrderTime;

    /**
     * 订单日志事件
     */
    @Field("LogEvent")
    private OrderLogEventEnum LogEvent;

    /**
     * 第三方接口日志
     */
    @Field("InterfaceLog")
    private String InterfaceLog;

    /**
     * 备注
     */
    @Field("LogMsg")
    private String LogMsg;

    /**
     * 日志记录时间
     */
    @Field("LogTime")
    private LocalDateTime LogTime;

    /**
     * 操作方
     */
    @Field("Operator")
    private String Operator;

    public long getOrderID() {
        return OrderID;
    }

    public void setOrderID(long orderID) {
        OrderID = orderID;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public LocalDateTime getOrderTime() {
        return OrderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        OrderTime = orderTime;
    }

    public OrderLogEventEnum getLogEvent() {
        return LogEvent;
    }

    public void setLogEvent(OrderLogEventEnum logEvent) {
        LogEvent = logEvent;
    }

    public String getInterfaceLog() {
        return InterfaceLog;
    }

    public void setInterfaceLog(String interfaceLog) {
        InterfaceLog = interfaceLog;
    }

    public String getLogMsg() {
        return LogMsg;
    }

    public void setLogMsg(String logMsg) {
        LogMsg = logMsg;
    }

    public LocalDateTime getLogTime() {
        return LogTime;
    }

    public void setLogTime(LocalDateTime logTime) {
        LogTime = logTime;
    }

    public String getOperator() {
        return Operator;
    }

    public void setOperator(String operator) {
        Operator = operator;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}
