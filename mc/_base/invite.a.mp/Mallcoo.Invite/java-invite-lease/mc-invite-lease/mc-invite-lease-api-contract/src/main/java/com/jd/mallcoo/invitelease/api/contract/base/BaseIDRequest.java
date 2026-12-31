package com.jd.mallcoo.invitelease.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 包含ID的请求基类
  */
@Data
@Schema(description = "包含ID的请求基类")
public class BaseIDRequest extends BaseMallIdRequest {

    /**
     * ID
     */
    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long ID;
}
