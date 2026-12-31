package com.jd.mallcoo.invitelease.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 邀请奖励详情请求
 */
@Schema(description = "邀请奖励详情请求")
public class InvitingRewardDetailRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "邀请记录ID")
    private Long rid;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getRid() {
        return rid;
    }

    public void setRid(Long rid) {
        this.rid = rid;
    }
}