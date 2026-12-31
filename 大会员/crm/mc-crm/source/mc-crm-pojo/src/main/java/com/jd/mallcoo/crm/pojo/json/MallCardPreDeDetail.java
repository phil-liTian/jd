package com.jd.mallcoo.crm.pojo.json;

import com.baomidou.mybatisplus.annotation.TableField;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 降级预计算周期详情
 */
public class MallCardPreDeDetail {
    /**
     * 降级规则ID
     */
    private long gradeChangeRuleId;

    /**
     * 升降级数值
     */
    private BigDecimal conditionValue;


    /**
     * MallCard升降级数值
     */
    private BigDecimal currentConditionValue;

    /**
     * 降级时间条件
     */
    private int deGradeTimeCondition;

    /**
     * 降级条件
     */
    private int deGradeCondition;

    /**
     * 升降级时间年条件（变为当前等级之日起n年内）
     */
    private int gradeTimeYearCondition;

    /**
     * 计算开始时间（StartTime）
     */
    private LocalDateTime startTime;

    /**
     * 计算结束时间（EndTime）
     */
    private LocalDateTime endTime;

    /**
     * 计算执行时间（RunTime）
     */
    private LocalDateTime runTime;

    /**
     * 是否降级（IsDe）
     */
    private boolean isDe;

    /**
     * 调整前等级（CardTypeBeforeID）
     */
    private long cardTypeBeforeId;

    /**
     * 调整前等级Level(零时保存，不参与计算)
     */
    private int cardTypeBeforeLevel;

    /**
     * 调整前等级名称（TitleBefore）
     */
    private String titleBefore;

    /**
     * 需要调整的目标等级（CardTypeAfterID）
     */
    private long cardTypeAfterId;

    /**
     * 需要调整的目标等级 Level(零时保存，不参与计算)
     */
    private int cardTypeAfterLevel;

    /**
     * 需要调整的目标等级名称（TitleAfter）
     */
    private String titleAfter;

    /**
     * 降级描述（Remark）
     */
    private String remark;

    /**
     * 自定义-年月日，数值
     */
    private Integer customNumber;

    /**
     * 商户IDs
     */
    private List<Long> shopIds;

    /**
     * 反选商户IDs
     */
    private List<Long> notShopIds;

    /**
     * 项目IDs
     */
    private List<Long> projectIds;

    /**
     * 反选项目IDs
     */
    private List<Long> notProjectIds;
    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    private Integer conditionType;

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }

    public List<Long> getNotShopIds() {
        return notShopIds;
    }

    public void setNotShopIds(List<Long> notShopIds) {
        this.notShopIds = notShopIds;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public List<Long> getNotProjectIds() {
        return notProjectIds;
    }

    public void setNotProjectIds(List<Long> notProjectIds) {
        this.notProjectIds = notProjectIds;
    }

    public Integer getCustomNumber() {
        if (customNumber == null) {
            return 0;
        }
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }


    public long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public BigDecimal getCurrentConditionValue() {
        return currentConditionValue;
    }

    public void setCurrentConditionValue(BigDecimal currentConditionValue) {
        this.currentConditionValue = currentConditionValue;
    }

    public int getDeGradeTimeCondition() {
        return deGradeTimeCondition;
    }

    public void setDeGradeTimeCondition(int deGradeTimeCondition) {
        this.deGradeTimeCondition = deGradeTimeCondition;
    }

    public int getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(int deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }

    public int getGradeTimeYearCondition() {
        return gradeTimeYearCondition;
    }

    public void setGradeTimeYearCondition(int gradeTimeYearCondition) {
        this.gradeTimeYearCondition = gradeTimeYearCondition;
    }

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

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
    }

    public boolean isDe() {
        return isDe;
    }

    public void setDe(boolean de) {
        isDe = de;
    }

    public long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public int getCardTypeBeforeLevel() {
        return cardTypeBeforeLevel;
    }

    public void setCardTypeBeforeLevel(int cardTypeBeforeLevel) {
        this.cardTypeBeforeLevel = cardTypeBeforeLevel;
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

    public int getCardTypeAfterLevel() {
        return cardTypeAfterLevel;
    }

    public void setCardTypeAfterLevel(int cardTypeAfterLevel) {
        this.cardTypeAfterLevel = cardTypeAfterLevel;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
