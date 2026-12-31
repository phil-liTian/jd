package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;

public class BonusHistoryUserGroupExport extends BonusHistoryUserProjectExport {
    /**
     * 项目ID from project id
     */
    @ExcelProperty(value = "项目id")
    private Long projectId;
    /**
     * 项目名称 from project pj_name
     */
    @ExcelProperty(value = "项目名称")
    private String projectName;
    /**
     * 积分池名称
     */
    @ExcelProperty(value = "积分池名称")
    private String bonusPoolName;
    /**
     * 积分池id
     */
    @ExcelProperty(value = "积分池id")
    private Long bonusPoolId;

    @ExcelProperty(value = "积分清零明细")
    private String bonusClearDetails;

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

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getBonusClearDetails() {
        return bonusClearDetails;
    }

    public void setBonusClearDetails(String bonusClearDetails) {
        this.bonusClearDetails = bonusClearDetails;
    }
}
