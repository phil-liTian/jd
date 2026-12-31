package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "项目经历")
public class EmployeeProjectVO {

    @Schema(description = "项目 ID", example = "1")
    private Long id;

    @Schema(description = "项目名称", example = "电商平台改版")
    private String name;

    @Schema(description = "担任角色", example = "后端负责人")
    private String role;

    @Schema(description = "开始年份", example = "2022")
    private Integer startYear;

    @Schema(description = "结束年份", example = "2023")
    private Integer endYear;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getRole() { return role; }
    public void setRole(String role) { this.role = role; }
    public Integer getStartYear() { return startYear; }
    public void setStartYear(Integer startYear) { this.startYear = startYear; }
    public Integer getEndYear() { return endYear; }
    public void setEndYear(Integer endYear) { this.endYear = endYear; }
}
