package com.jd.mallcoo.crm.pojo.json;

import java.time.LocalDateTime;

/**
 * 预保级记录
 */
public class MallCardPreRelegation {
    /**
     * 计算开始时间（StartTime）
     */
    private LocalDateTime startTime;

    /**
     * 计算结束时间（EndTime）
     */
    private LocalDateTime endTime;

    /**
     * 调整前等级（CardTypeBeforeID）
     */
    private long cardTypeBeforeId;

    /**
     * 调整前等级名称（TitleBefore）
     */
    private String titleBefore;

    /**
     * 需要调整的目标等级（CardTypeAfterID）
     */
    private long cardTypeAfterId;

    /**
     * 需要调整的目标等级名称（TitleAfter）
     */
    private String titleAfter;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }
}
