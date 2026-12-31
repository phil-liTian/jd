package com.jd.mallcoo.mp.mp.contract.response.weixin;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 微信图文素材模板DTO
 */
@Data
@Schema(description = "微信图文素材模板")
public class WeixinArticleTemplateDto {

    @Schema(description = "素材ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "多图文列表")
    @JsonProperty("ArticleList")
    private List<WeixinArticleDto> articleList;

    @Schema(description = "是否手动新增")
    @JsonProperty("IsMT")
    private Boolean isMT;

    @Schema(description = "微信图文mediaID")
    @JsonProperty("WxMediaID")
    private String wxMediaID;

    @Schema(description = "草稿mediaID")
    @JsonProperty("DraftMediaID")
    private String draftMediaID;

    @Schema(description = "发布ID")
    @JsonProperty("PublishID")
    private String publishID;

    @Schema(description = "发布状态")
    @JsonProperty("PublishStatus")
    private Integer publishStatus;

    @Schema(description = "发布结果时间")
    @JsonProperty("PublishResultTime")
    private LocalDateTime publishResultTime;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "创建人ID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "更新时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "更新人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "更新人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;
}
