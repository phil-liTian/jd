package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
public class ConsBonusHistoryPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 会员池id
     */
    private Long memberPoolId;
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
     * 商户id集合
     */
    private List<Long> shopIds;
    /**
     * 起始交易时间
     */
    private LocalDateTime tradeTimeStart;
    /**
     * 截止交易时间
     */
    private LocalDateTime tradeTimeEnd;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 起始录入时间
     */
    private LocalDateTime createTimeStart;
    /**
     * 截止录入时间
     */
    private LocalDateTime createTimeEnd;
    /**
     * 消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|
     */
    private Integer consBonusOrigin;
    /**
     * 积分池id
     */
    private Long bonusPoolId;

    /**
     * 交易流水号
     */
    private String tradeSerialNo;

    /**
     * 会员等级Id
     */
    private Long cardTypeId;

    /**
     * 积分金额
     */
    private BigDecimal amountStart;

    /**
     * 积分金额最大值
     */
    private BigDecimal amountEnd;

    /**
     * 支付方式
     */
    private Integer payType;

    /**
     * 作废状态 0:未设置，1：正常，2：废弃
     */
    private Integer discardStatus;

    /**
     * 审核状态
     */
    private Integer auditStatus;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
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

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public LocalDateTime getTradeTimeStart() {
        return tradeTimeStart;
    }

    public void setTradeTimeStart(LocalDateTime tradeTimeStart) {
        this.tradeTimeStart = tradeTimeStart;
    }

    public LocalDateTime getTradeTimeEnd() {
        return tradeTimeEnd;
    }

    public void setTradeTimeEnd(LocalDateTime tradeTimeEnd) {
        this.tradeTimeEnd = tradeTimeEnd;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public BigDecimal getAmountStart() {
        return amountStart;
    }

    public void setAmountStart(BigDecimal amountStart) {
        this.amountStart = amountStart;
    }

    public BigDecimal getAmountEnd() {
        return amountEnd;
    }

    public void setAmountEnd(BigDecimal amountEnd) {
        this.amountEnd = amountEnd;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }
}
