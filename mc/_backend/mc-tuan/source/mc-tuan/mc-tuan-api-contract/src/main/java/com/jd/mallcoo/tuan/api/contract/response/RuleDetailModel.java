package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.TuanGoodDetailDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券规则详情查询结果
 */
@Data
public class RuleDetailModel {
    /**
     * 券详情
     */
    @Schema(description = "券详情")
    @JsonProperty("TuanGoodDetail")
    private TuanGoodDetailDto tuanGoodDetail;
}
