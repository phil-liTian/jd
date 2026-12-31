package com.jd.mallcoo.tuan.task.core.client.request;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "获取商场企微授权信息入参")
public class GetPayChannelSupportListRequest {

    @Schema(description = "商场ID")
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
