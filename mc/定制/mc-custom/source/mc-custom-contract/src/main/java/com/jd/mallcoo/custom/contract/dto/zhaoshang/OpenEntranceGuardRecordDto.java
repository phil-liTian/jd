package com.jd.mallcoo.custom.contract.dto.zhaoshang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
public class OpenEntranceGuardRecordDto {

    @JsonProperty("Id")
    @ApiModelProperty(value = "Id",name = "Id")
    private long id;
    /**
     * 时间
     */
    @JsonProperty("CreateTime")
    @ApiModelProperty(value = "时间",name = "CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;


    /**
     * 配置ID
     */
    @JsonProperty("ConfigId")
    @ApiModelProperty(value = "配置ID",name = "ConfigId")
    private  long configId;
    /**
     * 通道名称
     */
    @ApiModelProperty(value = "通道名称",name = "ChannelName")
    @JsonProperty("ChannelName")
    private String channelName;

    /**
     * 对应第三方通道号
     */
    @ApiModelProperty(value = "对应第三方通道号",name = "ChannelID")
    @JsonProperty("ChannelID")
    private String channelId;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    @ApiModelProperty(value = "对应第三方通道号",name = "ChannelID")
    private  long userId;

    /**
     * 所需积分值
     */
    @JsonProperty("Bonus")
    @ApiModelProperty(value = "所需积分值",name = "Bonus")
    private double bonus ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public String getChannelId() {
        return channelId;
    }

    public void setChannelId(String channelId) {
        this.channelId = channelId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }
}
