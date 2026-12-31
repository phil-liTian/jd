package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 与微信的Article一致
 */
@Data
public class Article {

    /**
     * 描述
     */
    @JsonProperty("Description")
    @Schema(description = "描述")
    private String description;

    /**
     * 图片地址
     */
    @JsonProperty("PicUrl")
    @Schema(description = "图片地址")
    private String picUrl;

    /**
     * 标题
     */
    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    /**
     * 跳转到url
     */
    @JsonProperty("Url")
    @Schema(description = "跳转到url")
    private String url;
}
