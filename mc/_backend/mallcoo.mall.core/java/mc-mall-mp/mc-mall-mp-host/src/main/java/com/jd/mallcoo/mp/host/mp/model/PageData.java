package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 分页数据
 * @param <T> 数据类型
 */
@Data
@Schema(description = "分页数据")
public class PageData<T> {

    @JsonProperty("Data")
    @Schema(description = "数据列表")
    private List<T> data;

    @JsonProperty("Count")
    @Schema(description = "总记录数")
    private Long count;
}
