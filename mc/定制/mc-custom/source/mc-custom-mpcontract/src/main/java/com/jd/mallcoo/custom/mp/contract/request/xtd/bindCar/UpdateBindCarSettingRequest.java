package com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
public class UpdateBindCarSettingRequest extends BaseMallIDRequest {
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
     * 一个黑金卡账号下最多可绑定的车牌数量
     */
    @JsonProperty(value = "BindCarNumber")
    private int bindCarNumber;

    /**
     * 黑金卡用户每年添加车牌次数限制
     */
    @JsonProperty(value = "YearNumberLimited")
    private int yearNumberLimited;

    /**
     * 每车牌每年绑定人数限制
     */
    @JsonProperty(value = "PlateNoBindUserNumberLimited")
    private int plateNoBindUserNumberLimited;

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

    public int getYearNumberLimited() {
        return yearNumberLimited;
    }

    public void setYearNumberLimited(int yearNumberLimited) {
        this.yearNumberLimited = yearNumberLimited;
    }

    public int getPlateNoBindUserNumberLimited() {
        return plateNoBindUserNumberLimited;
    }

    public void setPlateNoBindUserNumberLimited(int plateNoBindUserNumberLimited) {
        this.plateNoBindUserNumberLimited = plateNoBindUserNumberLimited;
    }
}