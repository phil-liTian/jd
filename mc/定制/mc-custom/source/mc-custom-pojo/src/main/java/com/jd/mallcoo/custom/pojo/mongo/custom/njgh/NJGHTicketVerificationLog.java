package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 票务核销记录
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHTicketVerificationLog")
public class NJGHTicketVerificationLog extends BaseIDEntity {

    /**
     * 关联订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 关联订单ID
     */
    @Field("OrderId")
    private Long orderId;

    /**
     * 关联子订单ID
     */
    @Field("SubOrderId")
    private Long subOrderId;

    /**
     * 核销券码（唯一码）
     */
    @Field("UniqueCode")
    private String uniqueCode;

    /**
     * 核销操作人（工作人员）账号或姓名
     */
    @Field("OperatorName")
    private String operatorName;

    /**
     * 核销操作人ID（来自运营后台账号体系）
     */
    @Field("OperatorId")
    private Long operatorId;

    /**
     * 核销时间
     */
    @Field("VerifyTime")
    private LocalDateTime verifyTime;

    /**
     * 核销结果：1=成功，0=失败
     */
    @Field("Result")
    private Integer result;

    /**
     * 失败原因（result=0 时记录）
     */
    @Field("FailReason")
    private String failReason;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }

    public Long getSubOrderId() { return subOrderId; }
    public void setSubOrderId(Long subOrderId) { this.subOrderId = subOrderId; }

    public String getUniqueCode() { return uniqueCode; }
    public void setUniqueCode(String uniqueCode) { this.uniqueCode = uniqueCode; }

    public String getOperatorName() { return operatorName; }
    public void setOperatorName(String operatorName) { this.operatorName = operatorName; }

    public Long getOperatorId() { return operatorId; }
    public void setOperatorId(Long operatorId) { this.operatorId = operatorId; }

    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }

    public Integer getResult() { return result; }
    public void setResult(Integer result) { this.result = result; }

    public String getFailReason() { return failReason; }
    public void setFailReason(String failReason) { this.failReason = failReason; }
}