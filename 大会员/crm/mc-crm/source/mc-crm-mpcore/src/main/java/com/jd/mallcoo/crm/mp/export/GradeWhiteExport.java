package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;

public class GradeWhiteExport {
    /**
     * 记录id
     */
    @ExcelIgnore
    private Long id;
    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    private String mobile;

    /**
     * 开卡项目Id
     */
    @ExcelProperty("开卡项目Id")
    private Long projectId;

    /**
     * 开卡项目名称
     */
    @ExcelProperty("开卡项目名称")
    private String projectName;

    /**
     * 当前卡级Id
     */
    @ExcelProperty("当前卡级Id")
    private Long cardTypeId;

    /**
     * 当前卡级名称
     */
    @ExcelProperty("当前卡级名称")
    private String cardTypeTitle;

    /**
     * 保级进度
     */
    @ExcelProperty("保级进度")
    private String progress;

    /**
     * 计算执行时间
     */
    @ExcelProperty(value = "执行时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime runTime;

    /**
     * 更新时间
     */
    @ExcelProperty(value = "更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    /**
     * 更新人
     */
    @ExcelProperty("标记人")
    private String updater;

    /**
     * 保级进度
     */
    @ExcelProperty("保级进度")
    private String promotionProgress;

    /**
     * 升降级数值
     */
    @ExcelIgnore
    private BigDecimal conditionValue;

    /**
     * 当前会员升降级数值
     */
    @ExcelIgnore
    private BigDecimal currentConditionValue;

    /**
     * 降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于|
     */
    @ExcelIgnore
    private Integer deGradeCondition;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public String getProgress() {
        return progress;
    }

    public void setProgress(String progress) {
        this.progress = progress;
    }

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public String getPromotionProgress() {
        if (deGradeCondition == null) {
            return "";
        }
        String type = "";
        switch (deGradeCondition) {
            case 1:
            case 4:
                type = "积分";
                break;
            case 2:
                type = "元";
                break;
            case 3:
                type = "次数";
                break;
            default:
                break;
        }
        return MessageFormat.format("{0}/{1}{2}", currentConditionValue, conditionValue, type);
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

    public Integer getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(Integer deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }
}
