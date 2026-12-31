package com.example.demo.entity;

import java.util.List;

/** 一对多查询结果：员工 + 项目列表 */
public class EmployeeWithProjects {
    private Long id;
    private String name;
    private String department;
    private String position;
    // 嵌套集合，对应 <collection>
    private List<EmployeeProject> projects;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public List<EmployeeProject> getProjects() { return projects; }
    public void setProjects(List<EmployeeProject> projects) { this.projects = projects; }
}
