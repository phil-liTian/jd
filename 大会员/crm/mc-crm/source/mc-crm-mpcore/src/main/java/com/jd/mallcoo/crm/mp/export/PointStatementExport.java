package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;

import java.math.BigDecimal;

/**
 * 积分对账单导出类
 *
 * @author yuanchengman
 * @date 2021-01-12
 */
public class PointStatementExport {
    /**
     * 积分使用项目id
     */
    @ExcelIgnore
    private Long pointUsedProjectId;
    /**
     * 积分使用商场
     */
    @ExcelProperty(value = "积分使用商场")
    private String pointUsedProjectName;
    /**
     * 积分获得项目id
     */
    @ExcelIgnore
    private Long pointOriginProjectId;
    /**
     *积分获得商场
     */
    @ExcelProperty(value = "积分获得商场")
    private String pointOriginProjectName;
    /**
     *本期使用的积分
     */
    @ExcelProperty(value = "本期使用的积分")
    private BigDecimal bonus;

    public Long getPointUsedProjectId() {
        return pointUsedProjectId;
    }

    public void setPointUsedProjectId(Long pointUsedProjectId) {
        this.pointUsedProjectId = pointUsedProjectId;
    }

    public String getPointUsedProjectName() {
        return pointUsedProjectName;
    }

    public void setPointUsedProjectName(String pointUsedProjectName) {
        this.pointUsedProjectName = pointUsedProjectName;
    }

    public Long getPointOriginProjectId() {
        return pointOriginProjectId;
    }

    public void setPointOriginProjectId(Long pointOriginProjectId) {
        this.pointOriginProjectId = pointOriginProjectId;
    }

    public String getPointOriginProjectName() {
        return pointOriginProjectName;
    }

    public void setPointOriginProjectName(String pointOriginProjectName) {
        this.pointOriginProjectName = pointOriginProjectName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }
}
