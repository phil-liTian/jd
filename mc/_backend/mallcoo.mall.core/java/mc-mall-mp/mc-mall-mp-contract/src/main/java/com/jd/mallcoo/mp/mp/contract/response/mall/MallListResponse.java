package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场列表响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场列表响应")
public class MallListResponse {

    @JsonProperty("IsIndex")
    @Schema(description = "是否首页")
    private Boolean isIndex;

    @JsonProperty("ListCity")
    @Schema(description = "城市列表")
    private List<String> listCity;

    @JsonProperty("Url")
    @Schema(description = "URL")
    private String url;

    @JsonProperty("Data")
    @Schema(description = "商场列表")
    private List<MallDto> data;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;

    @JsonProperty("Count")
    @Schema(description = "总数")
    private Long count;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;
}
