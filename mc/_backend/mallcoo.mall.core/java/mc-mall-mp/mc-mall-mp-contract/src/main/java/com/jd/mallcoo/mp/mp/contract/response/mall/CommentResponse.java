package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 评论管理响应DTO
 * 对应 .NET MallController.Comment 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "评论管理响应")
public class CommentResponse {

    @JsonProperty("ShopList")
    @Schema(description = "商家列表")
    private List<ShopSimpleDto> shopList;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
