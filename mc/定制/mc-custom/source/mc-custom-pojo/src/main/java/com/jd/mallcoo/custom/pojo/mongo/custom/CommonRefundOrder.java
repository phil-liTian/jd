package com.jd.mallcoo.custom.pojo.mongo.custom;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.MemberCardReceiveModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveAddressModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 通用退款订单
 */
@Document(collection = "CommonRefundOrder")
public class CommonRefundOrder extends BaseIDEntity {

    /**
     * 退款业务来源 RefundOrderSourceEnum
     */
    @Field(value = "OrderSource")
    private Integer orderSource;

    /**
     * 业务订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /// <summary>
    /// 支付中心 退款ID
    /// </summary>
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /// <summary>
    /// 退款金额
    /// </summary>
    @Field(value = "RefundAmount")
    private double refundAmount;

    /// <summary>
    /// 支付单ID
    /// </summary>
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 退款状态 ServiceOrderRefundStatusEnum
     */
    @Field(value = "OrderRefundStatus")
    private Integer orderRefundStatus;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;

    public Integer getOrderSource() {
        return orderSource;
    }

    public void setOrderSource(Integer orderSource) {
        this.orderSource = orderSource;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public double getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(double refundAmount) {
        this.refundAmount = refundAmount;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public Integer getOrderRefundStatus() {
        return orderRefundStatus;
    }

    public void setOrderRefundStatus(Integer orderRefundStatus) {
        this.orderRefundStatus = orderRefundStatus;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
