package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 预约消息提醒
 */
@Data
public class ApplyTuanMsgV2Response {

    /**
     * 操作结果
     */
    @Schema(description = "操作结果")
    @JsonProperty("ApplyResult")
    private Boolean applyResult;

    /**
     * 展示内容
     */
    @Schema(description = "展示内容")
    @JsonProperty("ShowMessage")
    private String showMessage;

    /**
     * 提前多长时间提醒，分钟
     */
    @Schema(description = "提前多长时间提醒，分钟")
    @JsonProperty("RemindMinutes")
    private Integer remindMinutes;

    /**
     * 展示内容【无标签】
     */
    @Schema(description = "展示内容【无标签】")
    @JsonProperty("ShowLabelMessage")
    private String showLabelMessage;
}
