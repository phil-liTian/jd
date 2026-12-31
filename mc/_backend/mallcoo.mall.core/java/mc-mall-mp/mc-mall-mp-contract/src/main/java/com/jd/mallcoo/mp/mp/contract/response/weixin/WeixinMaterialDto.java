package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 微信素材DTO
 */
@Data
@Schema(description = "微信素材")
public class WeixinMaterialDto {

    @Schema(description = "素材ID")
    private Long id;

    @Schema(description = "标题")
    private String title;

    @Schema(description = "源素材URL")
    private String sourceUrl;

    @Schema(description = "素材类型")
    private String type;

    @Schema(description = "MediaID")
    private String mediaId;

    @Schema(description = "URL")
    private String url;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "创建人ID")
    private Long creatorID;

    @Schema(description = "创建人")
    private String creator;

    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @Schema(description = "更新人ID")
    private Long updatorID;

    @Schema(description = "更新人")
    private String updator;

    @Schema(description = "状态")
    private Integer status;
}
