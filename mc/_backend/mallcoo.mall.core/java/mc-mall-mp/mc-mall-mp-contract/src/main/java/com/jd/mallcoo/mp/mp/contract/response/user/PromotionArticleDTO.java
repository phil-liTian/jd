package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 活动图文DTO
 */
@Data
@Schema(description = "活动图文")
public class PromotionArticleDTO {

    @JsonProperty("Desc")
    @Schema(description = "图文内容")
    private String desc;

    @JsonProperty("ImgUrl")
    @Schema(description = "图片地址")
    private String imgUrl;
}