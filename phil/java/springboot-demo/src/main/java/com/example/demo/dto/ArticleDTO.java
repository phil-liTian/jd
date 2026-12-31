package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;

import java.util.List;

@Schema(description = "文章请求体")
public class ArticleDTO {

    @Schema(description = "文章 ID（更新时必传，创建时不传）", example = "64f1a2b3c4d5e6f7a8b9c0d1")
    private String id;

    @NotBlank
    @Schema(description = "标题", example = "Spring Boot 入门")
    private String title;

    @NotBlank
    @Schema(description = "正文内容", example = "Spring Boot 是...")
    private String content;

    @Schema(description = "作者名", example = "张三")
    private String authorName;

    @Schema(description = "标签列表", example = "[\"Java\", \"Spring\"]")
    private List<String> tags;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getContent() { return content; }
    public void setContent(String content) { this.content = content; }
    public String getAuthorName() { return authorName; }
    public void setAuthorName(String authorName) { this.authorName = authorName; }
    public List<String> getTags() { return tags; }
    public void setTags(List<String> tags) { this.tags = tags; }
}
