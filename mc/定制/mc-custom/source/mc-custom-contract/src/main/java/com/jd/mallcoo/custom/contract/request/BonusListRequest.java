package com.jd.mallcoo.custom.contract.request;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import java.time.LocalDateTime;

public class BonusListRequest extends BaseUserIdRequest {
    private LocalDateTime bonusStartTime;
    private LocalDateTime bonusEndTime;
    private Integer pageIndex;
    private Integer pageSize;
    private Integer projectType;

    public LocalDateTime getBonusStartTime() {
        return bonusStartTime;
    }

    public void setBonusStartTime(LocalDateTime bonusStartTime) {
        this.bonusStartTime = bonusStartTime;
    }

    public LocalDateTime getBonusEndTime() {
        return bonusEndTime;
    }

    public void setBonusEndTime(LocalDateTime bonusEndTime) {
        this.bonusEndTime = bonusEndTime;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }
}
