package com.example.demo.entity;

/** 一对一查询结果：员工 + 简历 */
public class EmployeeWithResume {
    private Long id;
    private String name;
    private String department;
    private String position;
    // 嵌套对象，对应 <association>
    private Resume resume;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public Resume getResume() { return resume; }
    public void setResume(Resume resume) { this.resume = resume; }
}
