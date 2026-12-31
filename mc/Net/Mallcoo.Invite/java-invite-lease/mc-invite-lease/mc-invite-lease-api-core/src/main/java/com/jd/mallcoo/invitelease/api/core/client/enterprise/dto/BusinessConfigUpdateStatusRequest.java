package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 企微配置状态更新请求
 * 对应 C# BusinessConfigUpdateStatusRequest
 */
public class BusinessConfigUpdateStatusRequest {
    
    /**
     * 状态 0-初始化 1-激活 2-未激活
     */
    @JsonProperty("status")
    private int status;
    
    /**
     * 记录更新者id
     */
    @JsonProperty("updatorId")
    private long updatorId;
    
    /**
     * 记录更新者名称
     */
    @JsonProperty("updator")
    private String updator;
    
    /**
     * 商品id
     */
    @JsonProperty("businessConfigId")
    private long businessConfigId;
    
    /**
     * 商场ID列表
     */
    @JsonProperty("channelIdList")
    private List<Long> channelIdList;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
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

    public long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }

    public List<Long> getChannelIdList() {
        return channelIdList;
    }

    public void setChannelIdList(List<Long> channelIdList) {
        this.channelIdList = channelIdList;
    }
}