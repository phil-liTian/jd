package com.jd.mallcoo.custom.pojo.mongo.custom.advertise;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Description 广告投放项目管理表
 * @Author qianbingshun.1
 * @Date 2026/1/4 14:53
 **/
@Document(value = "AdvertiseProjectManagement")
public class AdvertiseProjectManagement extends BaseMallIdEntity {

    @Field("MallName")
    private String mallName;

    /**
     * 广告渠道：趣实现
     */
    @Field("Channel")
    private String channel;

    /**
     * C端类型：微信小程序
     */
    @Field("CType")
    private String cType;

    @Field("MiniProgramName")
    private String miniProgramName;

    @Field("MiniProgramAppId")
    private String miniProgramAppId;

    @Field("ProjectSharingRatio")
    private Integer projectSharingRatio;

    @Field("OpenScreenAdvertiseCode")
    private String openScreenAdvertiseCode;

    /**
     * 启用状态，0：禁用，1：启用
     */
    @Field("EnableStatus")
    private Integer enableStatus;

    /**
     * 启用/禁用时间
     */
    @Field("EnableTime")
    private LocalDateTime enableTime;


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

    public String getMiniProgramName() {
        return miniProgramName;
    }

    public void setMiniProgramName(String miniProgramName) {
        this.miniProgramName = miniProgramName;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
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

    public Integer getEnableStatus() {
        return enableStatus;
    }

    public void setEnableStatus(Integer enableStatus) {
        this.enableStatus = enableStatus;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }
}
