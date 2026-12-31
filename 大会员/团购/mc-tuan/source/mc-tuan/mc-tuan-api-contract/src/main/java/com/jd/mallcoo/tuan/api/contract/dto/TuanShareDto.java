package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "团购分享信息")
public class TuanShareDto {

    @Schema(description = "图片地址")
    @JsonProperty("SharePicture")
    private String sharePicture;

    @Schema(description = "标题")
    @JsonProperty("ShareTitle")
    private String shareTitle;

    @Schema(description = "内容")
    @JsonProperty("ShareContent")
    private String shareContent;

}
