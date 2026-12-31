package com.jd.mallcoo.mp.mp.contract.request.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * BI数据分析请求
 *
 * @author mallcoo
 */
@Data
@Schema(description = "BI数据分析请求")
public class BiRequestModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * apiID
     */
    @JsonProperty("ApiID")
    @Schema(description = "apiID")
    private String apiID;

    /**
     * 时间范围
     */
    @JsonProperty("Injection")
    @Schema(description = "时间范围")
    private TimeRanges injection;
}
