package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 基础请求
 *
 * @author mallcoo
 */
@Schema(description = "基础请求")
public class BaseRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
