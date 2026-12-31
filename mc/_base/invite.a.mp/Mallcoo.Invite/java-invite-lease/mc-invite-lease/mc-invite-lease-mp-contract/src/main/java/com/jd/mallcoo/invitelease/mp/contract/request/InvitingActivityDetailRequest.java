package com.jd.mallcoo.invitelease.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 邀新活动详情请求
 * @author mallcoo
 */
@Schema(description = "邀新活动详情请求")
public class InvitingActivityDetailRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "活动ID（可选，编辑时提供）")
    private Long id;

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
}