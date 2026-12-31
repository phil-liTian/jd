package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ReturnConsumePayDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty("用户ID")
    private Long userId;

    /**
     * 会员ID
     */
    @ApiModelProperty("会员ID")
    private Long memberId;

    /**
     * 积分ID
     */
    @ApiModelProperty("积分ID")
    private Long bonusId;

    /**
     * 内部交易编号
     */
    @ApiModelProperty("内部交易编号")
    private String tradeId;

    /**
     * 业务关联ID
     */
    @ApiModelProperty("业务关联ID")
    private String refId;

    /**
     * 交易流水号
     */
    @ApiModelProperty("交易流水号")
    private String tradeSerialNo;

    /**
     * 交易单号
     */
    @ApiModelProperty("交易单号")
    private String tradeNo;

    /**
     * 退货推积分记录表id, return_bonus_history.id
     */
    @ApiModelProperty("退货推积分记录表id")
    private Long returnBonusHisId;

    /**
     * 支付方式。1：现金，2：支付宝，3：微信，4：银行卡，5：平安付，6：点评，7：其他，8：QQ钱包，9：银联云支付，10：支票，11：储值卡，12：优惠券
     */
    @ApiModelProperty("支付方式。1：现金，2：支付宝，3：微信，4：银行卡，5：平安付，6：点评，7：其他，8：QQ钱包，9：银联云支付，10：支票，11：储值卡，12：优惠券")
    private Integer payType;

    /**
     * 支付金额
     */
    @ApiModelProperty("支付金额")
    private BigDecimal amount;

    /**
     * 支付单号
     */
    @ApiModelProperty("支付单号")
    private String payNo;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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

    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public Long getReturnBonusHisId() {
        return this.returnBonusHisId;
    }

    public void setReturnBonusHisId(Long returnBonusHisId) {
        this.returnBonusHisId = returnBonusHisId;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getPayNo() {
        return payNo;
    }

    public void setPayNo(String payNo) {
        this.payNo = payNo;
    }

}
