package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 新闻公告DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "新闻公告")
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

    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
