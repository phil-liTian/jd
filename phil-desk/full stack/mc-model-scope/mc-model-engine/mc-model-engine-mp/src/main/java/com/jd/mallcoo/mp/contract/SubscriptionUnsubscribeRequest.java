package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 取消订阅请求
 *
 * @author mallcoo
 */
public class SubscriptionUnsubscribeRequest {

    /** 商场ID */
    @NotNull(message = "商场ID不能为空")
    @Schema(description = "商场ID", required = true)
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
