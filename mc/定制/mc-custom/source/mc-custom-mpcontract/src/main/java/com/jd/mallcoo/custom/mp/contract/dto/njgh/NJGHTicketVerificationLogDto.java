package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 门票核销记录列表项 DTO（B端）
 *
 * @author liuxiaoqing45
 */
public class NJGHTicketVerificationLogDto {

    /** 记录ID */
    private Long id;
    /** 预约编号/订单号 */
    private String orderNo;
    /** 订单ID */
    private Long orderId;
    /** 核销操作人姓名/账号 */
    private String operatorName;
    /** 核销操作人ID */
    private Long operatorId;
    /** 核销时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime verifyTime;
    /** 核销结果：1成功/0失败 */
    private Integer result;
    /** 核销结果文案（装配） */
    private String resultText;
    /** 失败原因（result=0时） */
    private String failReason;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }
    public String getOperatorName() { return operatorName; }
    public void setOperatorName(String operatorName) { this.operatorName = operatorName; }
    public Long getOperatorId() { return operatorId; }
    public void setOperatorId(Long operatorId) { this.operatorId = operatorId; }
    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }
    public Integer getResult() { return result; }
    public void setResult(Integer result) { this.result = result; }
    public String getResultText() { return resultText; }
    public void setResultText(String resultText) { this.resultText = resultText; }
    public String getFailReason() { return failReason; }
    public void setFailReason(String failReason) { this.failReason = failReason; }
}