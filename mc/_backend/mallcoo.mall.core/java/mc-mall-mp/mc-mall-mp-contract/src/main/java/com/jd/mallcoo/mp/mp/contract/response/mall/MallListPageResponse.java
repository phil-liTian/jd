package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场列表页面响应DTO
 * 对应 .NET MallController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场列表页面响应")
public class MallListPageResponse {

    @JsonProperty("IsIndex")
    @Schema(description = "是否首页")
    private Boolean isIndex;

    @JsonProperty("ListCity")
    @Schema(description = "城市列表")
    private List<String> listCity;

    @JsonProperty("Url")
    @Schema(description = "URL")
    private String url;
}
