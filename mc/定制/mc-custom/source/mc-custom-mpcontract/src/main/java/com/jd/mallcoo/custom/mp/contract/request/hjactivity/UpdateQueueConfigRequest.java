package com.jd.mallcoo.custom.mp.contract.request.hjactivity;


import io.swagger.annotations.ApiModelProperty;

public class UpdateQueueConfigRequest extends GetQueueConfigRequest {

    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "编号")
    private String configNo;

    @ApiModelProperty(value = "默认最大排队人数")
    private int maxQueue;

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

    public int getMaxQueue() {
        return maxQueue;
    }

    public void setMaxQueue(int maxQueue) {
        this.maxQueue = maxQueue;
    }
}
