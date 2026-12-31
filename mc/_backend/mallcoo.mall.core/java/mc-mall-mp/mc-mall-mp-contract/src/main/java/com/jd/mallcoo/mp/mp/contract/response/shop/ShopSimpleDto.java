package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户简要信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户简要信息")
public class ShopSimpleDto {

    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "商户名称")
    private String name;

    @JsonProperty("SecondaryName")
    @Schema(description = "商户别名")
    private String secondaryName;

    @JsonProperty("Logo")
    @Schema(description = "Logo")
    private String logo;
}
