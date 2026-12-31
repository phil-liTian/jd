package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 测试延迟响应DTO
 * 对应 .NET ServiceController.Delay
 *
 * @author mallcoo
 */
@Data
@Schema(description = "测试延迟响应")
public class DelayResponse {

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;

    @JsonProperty("Ms")
    @Schema(description = "延迟毫秒数")
    private Integer ms;

    @JsonProperty("ResultMs")
    @Schema(description = "实际延迟毫秒数")
    private Long resultMs;

    public DelayResponse() {
    }
}
