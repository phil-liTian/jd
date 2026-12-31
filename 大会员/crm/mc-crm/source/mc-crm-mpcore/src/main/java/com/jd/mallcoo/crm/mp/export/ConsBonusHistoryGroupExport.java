package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;

public class ConsBonusHistoryGroupExport extends ConsBonusHistoryProjectExport {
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
}
