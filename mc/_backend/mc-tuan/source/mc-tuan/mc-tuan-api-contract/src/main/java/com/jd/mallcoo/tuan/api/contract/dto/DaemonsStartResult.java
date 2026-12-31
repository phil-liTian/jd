package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class DaemonsStartResult {

    /**
     * 执行时间
     */
    @Schema(description = "执行时间")
    @JsonProperty("ExcuteTimes")
    private List<Double> excuteTimes;
}
