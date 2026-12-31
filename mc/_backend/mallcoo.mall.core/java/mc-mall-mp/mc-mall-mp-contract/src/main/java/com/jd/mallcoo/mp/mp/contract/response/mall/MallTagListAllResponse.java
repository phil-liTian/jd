package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取所有商场标签响应
 * 对应 .NET: MallTagListAll
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取所有商场标签响应")
public class MallTagListAllResponse {

    @JsonProperty("M")
    @Schema(description = "状态码")
    private Integer m;

    @JsonProperty("List")
    @Schema(description = "标签列表")
    private List<MallTagDto> list;
}
