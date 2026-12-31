package com.jd.mallcoo.crm.client.vo;

import java.time.LocalDateTime;

public class GetUpgradeRulesRequest {


    /**
     * 项目ID
     */
    private Long projectId;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 计算时间
     */
    private LocalDateTime calculateTime;

    /**
     * 当前卡等级ID
     */
    private Long cardTypeId;

    /**
     * 是否属于退货退积分重算：true代表是，false代表否
     */
    public boolean isRecalculate;

    public boolean getIsRecalculate() {
        return isRecalculate;
    }

    public void setIsRecalculate(boolean recalculate) {
        isRecalculate = recalculate;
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

    public LocalDateTime getCalculateTime() {
        return calculateTime;
    }

    public void setCalculateTime(LocalDateTime calculateTime) {
        this.calculateTime = calculateTime;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }
}
