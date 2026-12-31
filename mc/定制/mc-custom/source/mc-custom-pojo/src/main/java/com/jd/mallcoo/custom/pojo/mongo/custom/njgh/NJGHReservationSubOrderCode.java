package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 子单唯一码记录（每行一个UCode，按 PersonCount 拆）
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationSubOrderCode")
public class NJGHReservationSubOrderCode extends BaseIDEntity {

    /**
     * 主订单ID
     */
    @Field("OrderId")
    private Long orderId;

    /**
     * 主订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 所属子单ID
     */
    @Field("SubOrderId")
    private Long subOrderId;

    /**
     * 购票用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 预约参观日期（格式：yyyy-MM-dd）
     */
    @Field("ReserveDate")
    private String reserveDate;

    /**
     * UCode 唯一码（调 UcodeClient 获取后回写）
     */
    @Field("UniqueCode")
    private String uniqueCode;

    /**
     * 核销时间
     */
    @Field("VerifyTime")
    private LocalDateTime verifyTime;

    /**
     * 码记录状态（1待支付/2待核销/3已核销/4已取消/6已退款）
     */
    @Field("Status")
    private Integer status;

    /**
     * 取消时间
     */
    @Field("CancelTime")
    private LocalDateTime cancelTime;

    /**
     * 退款时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getSubOrderId() { return subOrderId; }
    public void setSubOrderId(Long subOrderId) { this.subOrderId = subOrderId; }

    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }

    public String getReserveDate() { return reserveDate; }
    public void setReserveDate(String reserveDate) { this.reserveDate = reserveDate; }

    public String getUniqueCode() { return uniqueCode; }
    public void setUniqueCode(String uniqueCode) { this.uniqueCode = uniqueCode; }

    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public LocalDateTime getCancelTime() { return cancelTime; }
    public void setCancelTime(LocalDateTime cancelTime) { this.cancelTime = cancelTime; }

    public LocalDateTime getRefundTime() { return refundTime; }
    public void setRefundTime(LocalDateTime refundTime) { this.refundTime = refundTime; }
}