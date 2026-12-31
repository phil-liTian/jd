package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class GetConsumeBonusREntity {
    /**
     * 项目ID
     */
    private Long projectID;

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * 获得积分
     */
    private BigDecimal bonus;

    /**
     * 当前可用积分
     */
    private BigDecimal curBonus;

    /**
     * 历史总积分
     */
    private BigDecimal totalBonus;

    /**
     * 备注信息
     */
    private String remark;

    /**
     * 第三个CRM系统，是否拍照积分只使用审批功能
     */
    private Boolean isOnlyMark;

    /**
     * 记录创建时间
     */
    private LocalDateTime createTime;

    /**
     * 是否第三个CRM系统
     */
    private Boolean isThirdCRM;

    /**
     * 交易ID
     */
    private String tradeID;

    /**
     * 卡级Id
     */
    private Long cardTypeId;

    /**
     * 基础消费积分
     */
    private BigDecimal basicConsumeBonus;

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getCurBonus() {
        return curBonus;
    }

    public void setCurBonus(BigDecimal curBonus) {
        this.curBonus = curBonus;
    }

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Boolean getOnlyMark() {
        return isOnlyMark;
    }

    public void setOnlyMark(Boolean onlyMark) {
        isOnlyMark = onlyMark;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Boolean getThirdCRM() {
        return isThirdCRM;
    }

    public void setThirdCRM(Boolean thirdCRM) {
        isThirdCRM = thirdCRM;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public void setBasicConsumeBonus(BigDecimal basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }

    public BigDecimal getBasicConsumeBonus() {
        return basicConsumeBonus;
    }
}
