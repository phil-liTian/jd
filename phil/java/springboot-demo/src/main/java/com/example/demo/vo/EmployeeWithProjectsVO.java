package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.util.List;

@Schema(description = "员工 + 项目列表（一对多）")
public class EmployeeWithProjectsVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "李四")
    private String name;

    @Schema(description = "部门", example = "产品部")
    private String department;

    @Schema(description = "职位", example = "产品经理")
    private String position;

    @Schema(description = "项目列表")
    private List<EmployeeProjectVO> projects;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public List<EmployeeProjectVO> getProjects() { return projects; }
    public void setProjects(List<EmployeeProjectVO> projects) { this.projects = projects; }
}
