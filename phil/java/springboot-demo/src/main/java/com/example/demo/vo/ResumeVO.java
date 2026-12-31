package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.time.LocalDateTime;

@Schema(description = "简历信息")
public class ResumeVO {

    @Schema(description = "简历 ID", example = "1")
    private Long id;

    @Schema(description = "学历", example = "本科")
    private String education;

    @Schema(description = "毕业院校", example = "清华大学")
    private String school;

    @Schema(description = "个人简介", example = "5 年 Java 开发经验")
    private String summary;

    @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
    private LocalDateTime createdAt;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getEducation() { return education; }
    public void setEducation(String education) { this.education = education; }
    public String getSchool() { return school; }
    public void setSchool(String school) { this.school = school; }
    public String getSummary() { return summary; }
    public void setSummary(String summary) { this.summary = summary; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
}
