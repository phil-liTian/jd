package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.AuditStatusConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Author: GYH
 * @Date: 2020/11/25 16:33
 */
public class BonusHistoryAuditExport {
    /**
     * 积分单号
     */
    @ExcelProperty(value = "积分单号")
    private Long id;
    /**
     * 会员卡号
     */
    @ExcelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 用户手机号
     */
    @ExcelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 积分时间
     */
    @ExcelProperty(value = "积分时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime bonusTime;
    /**
     * 积分类型
     */
    @ExcelProperty(value = "积分类型")
    private String actionName;
    /**
     * 应得积分
     */
    @ExcelProperty(value = "应得积分")
    private BigDecimal desiredBonus;
    /**
     * 实际获得积分
     */
    @ExcelProperty(value = "实际获得积分")
    private BigDecimal bonus;
    /**
     * 超上限原因
     */
    @ExcelProperty(value = "超上限原因")
    private String exceedLimitReason;
    /**
     * 状态
     */
    @ExcelProperty(value = "状态", converter = AuditStatusConverter.class)
    private Integer auditStatus;
    /**
     * 审核人
     */
    @ExcelProperty(value = "审核人")
    private String auditor;
    /**
     * 审核时间
     */
    @ExcelProperty(value = "审核时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime auditTime;
    /**
     * 备注
     */
    @ExcelProperty(value = "备注")
    private String auditRemark;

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

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getActionName() {
        return actionName;
    }

    public void setActionName(String actionName) {
        this.actionName = actionName;
    }

    public BigDecimal getDesiredBonus() {
        return desiredBonus;
    }

    public void setDesiredBonus(BigDecimal desiredBonus) {
        this.desiredBonus = desiredBonus;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public String getExceedLimitReason() {
        return exceedLimitReason;
    }

    public void setExceedLimitReason(String exceedLimitReason) {
        this.exceedLimitReason = exceedLimitReason;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }
}
