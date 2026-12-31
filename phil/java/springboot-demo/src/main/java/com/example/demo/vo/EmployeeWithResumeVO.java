package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "员工 + 简历（一对一）")
public class EmployeeWithResumeVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "张三")
    private String name;

    @Schema(description = "部门", example = "技术部")
    private String department;

    @Schema(description = "职位", example = "后端工程师")
    private String position;

    @Schema(description = "简历信息")
    private ResumeVO resume;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public ResumeVO getResume() { return resume; }
    public void setResume(ResumeVO resume) { this.resume = resume; }
}
