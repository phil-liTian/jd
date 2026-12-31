package com.jd.mallcoo.mp.mp.contract.request.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 时间范围集合
 *
 * @author mallcoo
 */
@Data
@Schema(description = "时间范围集合")
public class TimeRanges {

    /**
     * 时间范围列表
     */
    @JsonProperty("TimeRanges")
    @Schema(description = "时间范围列表")
    private List<TimeRange> timeRanges;
}
