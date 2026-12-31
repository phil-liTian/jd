package com.jd.mallcoo.mp.mp.contract.request.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 时间范围
 *
 * @author mallcoo
 */
@Data
@Schema(description = "时间范围")
public class TimeRange {

    /**
     * 开始时间
     */
    @JsonProperty("Start")
    @Schema(description = "开始时间")
    private String start;

    /**
     * 结束时间
     */
    @JsonProperty("End")
    @Schema(description = "结束时间")
    private String end;
}
