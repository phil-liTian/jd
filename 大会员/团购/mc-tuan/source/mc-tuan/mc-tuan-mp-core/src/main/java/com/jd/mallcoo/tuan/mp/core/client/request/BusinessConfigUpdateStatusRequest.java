package com.jd.mallcoo.tuan.mp.core.client.request;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.ArrayList;
import java.util.List;

public class BusinessConfigUpdateStatusRequest {

    @Schema(description = "配置ID")
    private long businessConfigId;

    @Schema(description = "自定义参数")
    private List<Long> params;

    @Schema(description = "状态 0-初始化 1-激活 2-未激活")
    private int status;

    @Schema(description = "记录更新者用户名")
    private String updator;

    @Schema(description = "记录更新者id")
    private long updatorId;

    @Schema(description = "渠道id列表")
    private List<Long> channelIdList;

    public BusinessConfigUpdateStatusRequest() {
        params = new ArrayList<>();
        channelIdList = new ArrayList<>();
    }

    public long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }

    public List<Long> getParams() {
        return params;
    }

    public void setParams(List<Long> params) {
        this.params = params;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public List<Long> getChannelIdList() {
        return channelIdList;
    }

    public void setChannelIdList(List<Long> channelIdList) {
        this.channelIdList = channelIdList;
    }
}