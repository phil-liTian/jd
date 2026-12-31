package com.jd.mallcoo.open.contract.service.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AppDTO {

    /**
     * 应用ID
     */
    @ApiModelProperty("应用ID")
    private String id;

    /**
     * 应用名称
     */
    @ApiModelProperty("应用名称")
    private String name;

    /**
     * 应用简介
     */
    @ApiModelProperty("应用简介")
    private String desc;

    /**
     * 应用logo
     */
    @ApiModelProperty("应用logo")
    private String logo;

    /**
     * 应用类型 1-集团 2-项目 3-平台
     */
    @ApiModelProperty("应用类型 1-集团 2-项目 3-平台")
    private int orgType;

    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long mallId;

    /**
     * 项目名称
     */
    @ApiModelProperty("项目名称")
    private String mallName;

    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long mallGroupId;

    /**
     * 集团名称
     */
    @ApiModelProperty("集团名称")
    private String mallGroupName;

    /**
     * 开发者ID
     */
    @ApiModelProperty("开发者ID")
    private long devId;

    /**
     * 开发者名称
     */
    @ApiModelProperty("开发者名称")
    private String devName;

    /**
     * 是否永久有效
     */
    @ApiModelProperty("是否永久有效")
    private boolean isPerpetual;

    /**
     * 应用有效开始时间[IsPerpetual等于false时有效]
     */
    @ApiModelProperty("应用有效开始时间")
    private LocalDateTime beginTime;

    /**
     * 应用有效结束时间[IsPerpetual等于false时有效]
     */
    @ApiModelProperty("应用有效结束时间")
    private LocalDateTime endTime;

    /**
     * 状态 1-启用 0-冻结
     */
    @ApiModelProperty("状态 1-启用 0-冻结")
    private int state;

    /**
     * 项目权限
     */
    @ApiModelProperty("项目权限")
    private List<Long> mallIdList;

    /**
     * 是否是基础应用类型
     */
    @ApiModelProperty("是否是基础应用类型")
    private boolean isBaseType;

    /**
     * 应用类型ID
     */
    @ApiModelProperty("应用类型ID")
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

    public String getDevName() {
        return devName;
    }

    public void setDevName(String devName) {
        this.devName = devName;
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

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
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
