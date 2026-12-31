package com.jd.mallcoo.custom.contract.response.advertise;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @Description 广告投放项目管理
 * @Author qianbingshun.1
 * @Date 2026/1/5 11:51
 **/
public class AdvertisePMResponse {

    @ApiModelProperty("ID")
    private Long id;

    @ApiModelProperty("项目ID")
    @JsonProperty("MallID")
    private long mallID;

    @ApiModelProperty("项目名称")
    private String mallName;

    @ApiModelProperty("广告渠道")
    private String channel;

    @ApiModelProperty("C端类型")
    private String cType;

    @ApiModelProperty("小程序APPID")
    private String miniProgramAppId;

    @ApiModelProperty("小程序名称")
    private String miniProgramName;

    /**
     * 启用状态，0：禁用，1：启用
     */
    @ApiModelProperty("启用状态，0：禁用，1：启用")
    private Integer enableStatus;

    @ApiModelProperty("项目分成比例")
    private Integer projectSharingRatio;

    @ApiModelProperty("开屏广告Code")
    private String openScreenAdvertiseCode;

    @ApiModelProperty("创建人ID")
    private long creatorId;

    @ApiModelProperty("创建人名称")
    private String creator;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty("创建时间")
    private LocalDateTime createTime;

    @ApiModelProperty("修改人ID")
    private long updatorId;

    @ApiModelProperty("修改人名称")
    private String updator;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty("修改时间")
    private LocalDateTime updateTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getcType() {
        return cType;
    }

    public void setcType(String cType) {
        this.cType = cType;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getMiniProgramName() {
        return miniProgramName;
    }

    public void setMiniProgramName(String miniProgramName) {
        this.miniProgramName = miniProgramName;
    }

    public Integer getEnableStatus() {
        return enableStatus;
    }

    public void setEnableStatus(Integer enableStatus) {
        this.enableStatus = enableStatus;
    }

    public Integer getProjectSharingRatio() {
        return projectSharingRatio;
    }

    public void setProjectSharingRatio(Integer projectSharingRatio) {
        this.projectSharingRatio = projectSharingRatio;
    }

    public String getOpenScreenAdvertiseCode() {
        return openScreenAdvertiseCode;
    }

    public void setOpenScreenAdvertiseCode(String openScreenAdvertiseCode) {
        this.openScreenAdvertiseCode = openScreenAdvertiseCode;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
