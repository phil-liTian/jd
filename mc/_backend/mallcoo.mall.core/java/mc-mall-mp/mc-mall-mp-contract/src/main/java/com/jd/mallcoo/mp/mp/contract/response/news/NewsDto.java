package com.jd.mallcoo.mp.mp.contract.response.news;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 新闻资讯DTO
 * 对应 .NET News 实体
 *
 * @author mallcoo
 */
@Data
@Schema(description = "新闻资讯DTO")
public class NewsDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    @JsonProperty("Content")
    @Schema(description = "内容")
    private String content;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("CategoryID")
    @Schema(description = "类别ID 1|新功能 2|公告")
    private Integer categoryID;

    @JsonProperty("Category")
    @Schema(description = "类别名称")
    private String category;

    @JsonProperty("PlatformID")
    @Schema(description = "平台ID")
    private Integer platformID;

    @JsonProperty("Platform")
    @Schema(description = "平台名称")
    private String platform;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateUserID")
    @Schema(description = "更新人ID")
    private Long updateUserID;

    @JsonProperty("UpdateUser")
    @Schema(description = "更新人")
    private String updateUser;

    @JsonProperty("PubDateStart")
    @Schema(description = "发布开始时间")
    private LocalDateTime pubDateStart;
}
