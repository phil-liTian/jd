package com.jd.mallcoo.mp.mp.contract.request.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 冻结/解冻商户请求DTO
 */
@Data
@Schema(description = "冻结/解冻商户请求")
public class FrozenShopRequest {

    @Schema(description = "商场ID", required = true)
    @JsonProperty("mallid")
    private String mallid;

    @Schema(description = "商户ID列表", required = true)
    @JsonProperty("sid")
    private List<String> sid;

    @Schema(description = "状态", example = "2")
    @JsonProperty("status")
    private Integer status;
}