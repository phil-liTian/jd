package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-11-21
 */
@Document(collection = "XingHeBindCarSetting")
public class BindCarSetting extends BaseEntity {

    /**
     * 项目id
     */
    @Field(value = "ProjectId")
    private long projectId;
    /**
     * 项目类型
     * 1:集团
     * 2：商场
     */
    @Field(value = "ProjectType")
    private int projectType;

    /**
     * 一个账号下最多可绑定的车牌数量
     */
    @Field(value = "BindCarNumber")
    private int bindCarNumber;

    /**
     * 月绑定上线
     */
    @Field(value = "MonthNumberLimited")
    private int monthNumberLimited;

    /**
     * 月车牌绑定次数上线
     */
    @Field(value = "MonthPlateNoNumberLimited")
    private int monthPlateNoNumberLimited;

    /**
     * 月车牌绑定人数上线
     */
    @Field(value = "MonthPlateNoBindUserNumberLimited")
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
