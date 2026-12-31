package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 分页基础模型
 * @param <T> 数据类型
 */
@Data
@Schema(description = "分页基础模型")
public class BasePageModel<T> {

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private Long totalCount;

    @JsonProperty("DataList")
    @Schema(description = "数据列表")
    private T dataList;
}
