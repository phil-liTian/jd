package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户排序配置DTO
 */
@Data
@Schema(description = "商户排序配置")
public class ShopCollateDTO {

    @JsonProperty("IsChecked")
    @Schema(description = "是否选中")
    private Boolean isChecked;

    @JsonProperty("ShopSort")
    @Schema(description = "排序类型")
    private Integer shopSort;

    @JsonProperty("Name")
    @Schema(description = "排序名称")
    private String name;
}