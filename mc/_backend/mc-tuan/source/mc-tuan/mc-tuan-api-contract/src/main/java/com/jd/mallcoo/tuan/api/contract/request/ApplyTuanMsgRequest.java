package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 预约提醒请求模型
 */
@Data
public class ApplyTuanMsgRequest {

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    @JsonProperty("TuanId")
    private Long tuanId;

    /**
     * 是否取消提醒
     */
    @Schema(description = "是否取消提醒")
    @JsonProperty("Canceled")
    private Boolean canceled;
}
