package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ConsumePromotionDTO extends DTOBase {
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
    @ApiModelProperty("用户ID from user id")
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
     * 消费单ID
     */
    @ApiModelProperty("消费单ID")
    private Long consumeId;

    /**
     * 优惠类型 0：未配置，1：折扣，2：满减，3：随机立减，4：免运费，5：积分抵扣，6：优惠券，500：其他
     */
    @ApiModelProperty("优惠类型 0：未配置，1：折扣，2：满减，3：随机立减，4：免运费，5：积分抵扣，6：优惠券，500：其他")
    private Integer promotionType;

    /**
     * 优惠规则编码
     */
    @ApiModelProperty("优惠规则编码")
    private String ruleNo;

    /**
     * 优惠码
     */
    @ApiModelProperty("优惠码")
    private String no;

    /**
     * 优惠说明
     */
    @ApiModelProperty("优惠说明")
    private String cpDesc;

    /**
     * 优惠金额
     */
    @ApiModelProperty("优惠金额")
    private BigDecimal amount;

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

    public Long getConsumeId() {
        return consumeId;
    }

    public void setConsumeId(Long consumeId) {
        this.consumeId = consumeId;
    }

    public Integer getPromotionType() {
        return promotionType;
    }

    public void setPromotionType(Integer promotionType) {
        this.promotionType = promotionType;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getNo() {
        return no;
    }

    public void setNo(String no) {
        this.no = no;
    }

    public String getCpDesc() {
        return cpDesc;
    }

    public void setCpDesc(String cpDesc) {
        this.cpDesc = cpDesc;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
}
