package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.mp.contract.request.ConsumePayMPModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
public class CsTicketBonusInsertParam {
    /**
     * 客服台积分id
     */
    private Long id;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 会员id
     */
    private Long memberId;
    /**
     * 商户id
     */
    private Long shopId;
    /**
     * 消费金额
     */
    private BigDecimal amount;
    /**
     * 消费时间
     */
    private LocalDateTime tradeTime;
    /**
     * 交易流水号
     */
    private String tradeSerialNo;
    /**
     * pos机号
     */
    private String deviceId;
    /**
     * 备注
     */
    private String remark;

    /**
     * 支付明细
     */
    private List<ConsumePayMPModel> consumePay;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ConsumePayMPModel> getConsumePay() {
        return this.consumePay;
    }

    public void setConsumePay(List<ConsumePayMPModel> consumePay) {
        this.consumePay = consumePay;
    }
}
