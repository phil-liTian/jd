package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取平台商场收款账号请求参数
 */
@Data
public class PlatformMallPayAccountRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    @Schema(description = "商场ID")
    private long mallId;

    /**
     * 分账收款账号类型：统一收款账号为1
     */
    @JsonProperty("Type")
    @Schema(description = "分账收款账号类型：统一收款账号为1")
    private int type;

    public PlatformMallPayAccountRequest(long mallId, int type) {
        this.mallId = mallId;
        this.type = type;
    }
}
