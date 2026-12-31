package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
public class UpdateBindCarSettingRequest {
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectId")
    private long projectId;
    /**
     * 项目类型
     * 1:集团
     * 2：商场
     */
    @JsonProperty(value = "ProjectType")
    private int projectType;

    /**
     * 一个账号下最多可绑定的车牌数量
     */
    @JsonProperty(value = "BindCarNumber")
    private int bindCarNumber;

    /**
     * 月绑定上线
     */
    @JsonProperty(value = "MonthNumberLimited")
    private int monthNumberLimited;
    /**
     * 月车牌绑定次数上线
     */
    @JsonProperty(value = "MonthPlateNoNumberLimited")
    private int monthPlateNoNumberLimited;

    /**
     * 月车牌绑定人数上线
     */
    @JsonProperty(value = "MonthPlateNoBindUserNumberLimited")
    private int monthPlateNoBindUserNumberLimited;

    public int getMonthPlateNoBindUserNumberLimited() {
        return monthPlateNoBindUserNumberLimited;
    }

    public void setMonthPlateNoBindUserNumberLimited(int monthPlateNoBindUserNumberLimited) {
        this.monthPlateNoBindUserNumberLimited = monthPlateNoBindUserNumberLimited;
    }

    public int getMonthPlateNoNumberLimited() {
        return monthPlateNoNumberLimited;
    }

    public void setMonthPlateNoNumberLimited(int monthPlateNoNumberLimited) {
        this.monthPlateNoNumberLimited = monthPlateNoNumberLimited;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }

    public int getBindCarNumber() {
        return bindCarNumber;
    }

    public void setBindCarNumber(int bindCarNumber) {
        this.bindCarNumber = bindCarNumber;
    }

    public int getMonthNumberLimited() {
        return monthNumberLimited;
    }

    public void setMonthNumberLimited(int monthNumberLimited) {
        this.monthNumberLimited = monthNumberLimited;
    }
}
