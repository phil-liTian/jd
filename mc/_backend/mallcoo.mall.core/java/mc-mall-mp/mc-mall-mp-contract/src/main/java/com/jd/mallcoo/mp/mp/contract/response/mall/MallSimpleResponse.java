package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场首页简化响应DTO
 * 对应 .NET MallController.Index 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场首页简化响应")
public class MallSimpleResponse {

    @JsonProperty("View")
    @Schema(description = "视图名称")
    private String view;
}
