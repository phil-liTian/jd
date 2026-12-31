package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 产品包DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "产品包")
public class ProductPackageDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Code")
    @Schema(description = "编码")
    private String code;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;
}
