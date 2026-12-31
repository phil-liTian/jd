package com.jd.mallcoo.crm.message.model;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分变更事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusChangeEvent extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 业务单号
     */
    private String refId;

    /**
     * 积分类型
     */
    private Integer bonusAction;

    /**
     * 变更积分
     */
    private BigDecimal updatedBonus;

    /**
     * 变更后用户可用积分
     */
    private BigDecimal usableBonus;

    /**
     * 变更时间
     */
    private LocalDateTime changeTime;

    /**
     * 备注
     */
    private String remark;

    /**
     * 业务来源id
     */
    private String businessSourceId;

    /**
     * 业务来源自定义数据
     */
    private String businessSourceData;

    /**
     * 会员卡当前卡级id
     */
    private Long cardTypeId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public BigDecimal getUpdatedBonus() {
        return updatedBonus;
    }

    public void setUpdatedBonus(BigDecimal updatedBonus) {
        this.updatedBonus = updatedBonus;
    }

    public BigDecimal getUsableBonus() {
        return usableBonus;
    }

    public void setUsableBonus(BigDecimal usableBonus) {
        this.usableBonus = usableBonus;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }
}
