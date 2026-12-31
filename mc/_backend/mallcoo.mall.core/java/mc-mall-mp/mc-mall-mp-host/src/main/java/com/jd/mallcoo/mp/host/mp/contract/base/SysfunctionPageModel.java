package com.jd.mallcoo.mp.host.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 系统功能分页模型
 * 对应 .NET: BasePageModel<T>（仅 TotalCount + DataList 两个字段）
 */
@Data
@Schema(description = "系统功能分页模型")
public class SysfunctionPageModel<T> implements Serializable {

    private static final long serialVersionUID = 1L;

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private Long totalCount;

    @JsonProperty("DataList")
    @Schema(description = "数据列表")
    private T dataList;
}
