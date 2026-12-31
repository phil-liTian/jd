package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class ChangeQueueConfigStatusRequest extends GetQueueConfigRequest{

    @ApiModelProperty(value = "排队配置ID")
    private Long id;
    @ApiModelProperty(value = "排队状态: true/开启；false/关闭；")
    private boolean openQueue;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public boolean isOpenQueue() {
        return openQueue;
    }

    public void setOpenQueue(boolean openQueue) {
        this.openQueue = openQueue;
    }
}
