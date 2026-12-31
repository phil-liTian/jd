package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.IsDeConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2022-04-13
 */
public class MemberPreDeExport {
    /**
     * 主键
     */
    @ExcelProperty("主键")
    private Long id;
    /**
     * 会员池
     */
    @ExcelProperty("会员池")
    private String memberPoolName;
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
     * 开卡商场
     */
    @ExcelProperty("开卡商场")
    private String projectName;
    /**
     * 当前卡等级
     */
    @ExcelProperty("当前卡等级")
    private String titleBefor;
    /**
     * 目标卡等级
     */
    @ExcelProperty("目标卡等级")
    private String titleAfter;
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

    /**
     * 降级或保级
     */
    @ExcelProperty(value = "降级或保级", converter = IsDeConverter.class)
    private Integer isDe;
    /**
     * 执行时间
     */
    @ExcelProperty(value = "执行时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime runTime;
    /**
     * 计算周期开始时间
     */
    @ExcelProperty(value = "计算周期开始时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime startTime;
    /**
     * 计算周期截止时间
     */
    @ExcelProperty(value = "计算周期截止时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime endTime;
    /**
     * 更新时间
     */
    @ExcelProperty(value = "更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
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

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getTitleBefor() {
        return titleBefor;
    }

    public void setTitleBefor(String titleBefor) {
        this.titleBefor = titleBefor;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public String getPromotionProgress() {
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

    public Integer getIsDe() {
        return isDe;
    }

    public void setIsDe(Integer isDe) {
        this.isDe = isDe;
    }

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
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

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
