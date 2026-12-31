package com.jd.mallcoo.cardvoucher.contract.dto.mp;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 基础分页参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "基础分页参数")
public class BasePageListParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 数量
     */
    @Schema(description = "数量")
//    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 页数
     */
    @Schema(description = "页数")
//    @JsonProperty("PageIndex")
    private Integer pageIndex;
}
