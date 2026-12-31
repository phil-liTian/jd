package com.jd.mallcoo.open.contract.mpapi;

import com.fasterxml.jackson.annotation.JsonFormat;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class UpdateAppRequest {

    /**
     * 主键id
     */
    @NotNull
    private String id;

    /**
     * 应用名称
     */
    @NotNull
    private String name;

    /**
     * 应用简介
     */
    @NotNull
    private String desc;

    /**
     * 应用logo
     */
    private String logo;

    /**
     * 组织类型  1集团  2项目  3内部
     */
    @NotNull
    private int orgType;

    /**
     * 项目ID
     */
    private Long mallId;

    /**
     * 项目名称
     */
    private String mallName;

    /**
     * 集团ID
     */
    private Long mallGroupId;

    /**
     * 集团名称
     */
    private String mallGroupName;

    /**
     * 开发者ID
     */
    @NotNull
    private long devId;

    /**
     * 是否永久有效
     */
    private boolean isPerpetual;

    /**
     * 应用有效开始时间[IsPerpetual等于false时有效]
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime beginTime;

    /**
     * 应用有效结束时间[IsPerpetual等于false时有效]
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 项目权限
     */
    private List<Long> mallIdList;

    /**
     * 是否是基础应用类型
     */
    private boolean isBaseType;

    /**
     * 应用类型ID
     */
    private long appTypeId;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getOrgType() {
        return orgType;
    }

    public void setOrgType(int orgType) {
        this.orgType = orgType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public String getMallGroupName() {
        return mallGroupName;
    }

    public void setMallGroupName(String mallGroupName) {
        this.mallGroupName = mallGroupName;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public boolean getIsPerpetual() {
        return isPerpetual;
    }

    public void setIsPerpetual(boolean perpetual) {
        isPerpetual = perpetual;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public List<Long> getMallIdList() {
        return mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }

    public boolean getIsBaseType() {
        return isBaseType;
    }

    public void setIsBaseType(boolean baseType) {
        isBaseType = baseType;
    }

    public long getAppTypeId() {
        return appTypeId;
    }

    public void setAppTypeId(long appTypeId) {
        this.appTypeId = appTypeId;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }
}
