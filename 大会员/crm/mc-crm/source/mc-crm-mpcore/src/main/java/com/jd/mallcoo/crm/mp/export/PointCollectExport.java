package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;

import java.math.BigDecimal;

/**
 * 商场统计积分情况导出
 *
 * @author yuanchengman
 * @date 2021-01-12
 */
public class PointCollectExport {
    /**
     * 项目id
     */
    @ExcelIgnore
    private Long projectId;
    /**
     * 项目名称
     */
    @ExcelProperty("商场")
    private String projectName;
    /**
     * 本期获得总积分
     */
    @ExcelProperty("本期获得总积分")
    private BigDecimal totalBonus;
    /**
     * 本期消耗总积分
     */
    @ExcelProperty("本期消耗总积分")
    private BigDecimal usedBonus;
    /**
     * 本期清零积分
     */
    @ExcelProperty("本期清零积分")
    private BigDecimal clearingBonus;
    /**
     * 本期差额
     */
    @ExcelProperty("本期差额")
    private BigDecimal differenceBonus;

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

    public BigDecimal getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(BigDecimal totalBonus) {
        this.totalBonus = totalBonus;
    }

    public BigDecimal getUsedBonus() {
        return usedBonus;
    }

    public void setUsedBonus(BigDecimal usedBonus) {
        this.usedBonus = usedBonus;
    }

    public BigDecimal getClearingBonus() {
        return clearingBonus;
    }

    public void setClearingBonus(BigDecimal clearingBonus) {
        this.clearingBonus = clearingBonus;
    }

    public BigDecimal getDifferenceBonus() {
        return differenceBonus;
    }

    public void setDifferenceBonus(BigDecimal differenceBonus) {
        this.differenceBonus = differenceBonus;
    }
}
