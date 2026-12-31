package com.jd.mallcoo.datarepair.domain;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
public class UserActiveExcelModel {
    @ExcelProperty(value = "project_id")
    private Long projectId;
    @ExcelProperty(value = "user_id")
    private Long userId;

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
}
