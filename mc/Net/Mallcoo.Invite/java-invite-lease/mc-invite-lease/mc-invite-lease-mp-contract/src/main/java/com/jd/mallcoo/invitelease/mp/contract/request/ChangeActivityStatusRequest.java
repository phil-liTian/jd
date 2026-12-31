package com.jd.mallcoo.invitelease.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 更新邀新活动状态请求
 */
@Schema(description = "更新邀新活动状态请求")
public class ChangeActivityStatusRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "活动ID（可选，用于排除当前活动）")
    private Long id;

    @Schema(description = "状态值（2-上线，其他-下线）")
    private Long status;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getStatus() {
        return status;
    }

    public void setStatus(Long status) {
        this.status = status;
    }
}