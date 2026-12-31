package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class GetQueueConfigResponse {

    @ApiModelProperty(value = "是否开启排队")
    private boolean openQueue;

    @ApiModelProperty(value = "到时排队停止")
    private boolean endQueue;

    public boolean isEndQueue() {
        return endQueue;
    }

    public void setEndQueue(boolean endQueue) {
        this.endQueue = endQueue;
    }

    @ApiModelProperty(value = "是否允许员工线下代取号")
    private boolean allowOffline;

    public boolean isAllowOffline() {
        return allowOffline;
    }

    public void setAllowOffline(boolean allowOffline) {
        this.allowOffline = allowOffline;
    }

    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "编号")
    private String configNo;

    @ApiModelProperty(value = "设置排队人数")
    private int maxQueue;

    @ApiModelProperty(value = "排队中人数")
    private int queueCount;

    @ApiModelProperty(value = "剩余可排队人数")
    private int remainCount;

    @ApiModelProperty(value = "是否开启申请人数限制")
    private boolean enableLimitNumber;

    @ApiModelProperty(value = "限制人数")
    private int limitNumber;

    public int getMaxQueue() {
        return maxQueue;
    }

    public void setMaxQueue(int maxQueue) {
        this.maxQueue = maxQueue;
    }

    public boolean isEnableLimitNumber() {
        return enableLimitNumber;
    }

    public void setEnableLimitNumber(boolean enableLimitNumber) {
        this.enableLimitNumber = enableLimitNumber;
    }

    public int getLimitNumber() {
        return limitNumber;
    }

    public void setLimitNumber(int limitNumber) {
        this.limitNumber = limitNumber;
    }

    public int getQueueCount() {
        return queueCount;
    }

    public void setQueueCount(int queueCount) {
        this.queueCount = queueCount;
    }

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

    public boolean isOpenQueue() {
        return openQueue;
    }

    public void setOpenQueue(boolean openQueue) {
        this.openQueue = openQueue;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

}
