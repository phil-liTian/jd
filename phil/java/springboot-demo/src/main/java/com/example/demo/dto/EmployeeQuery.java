package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;

@Schema(description = "员工查询条件")
public class EmployeeQuery {

    @Schema(description = "姓名（模糊匹配）", example = "张")
    private String name;

    @Schema(description = "部门", example = "技术部")
    private String department;

    @Schema(description = "职位", example = "工程师")
    private String position;

    @Schema(description = "状态：1=正常，0=离职", example = "1")
    private Integer status;

    @Schema(description = "最低薪资", example = "10000")
    private BigDecimal minSalary;

    @Schema(description = "最高薪资", example = "30000")
    private BigDecimal maxSalary;

    @Schema(description = "最小年龄", example = "20")
    private Integer minAge;

    @Schema(description = "最大年龄", example = "40")
    private Integer maxAge;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public BigDecimal getMinSalary() { return minSalary; }
    public void setMinSalary(BigDecimal minSalary) { this.minSalary = minSalary; }
    public BigDecimal getMaxSalary() { return maxSalary; }
    public void setMaxSalary(BigDecimal maxSalary) { this.maxSalary = maxSalary; }
    public Integer getMinAge() { return minAge; }
    public void setMinAge(Integer minAge) { this.minAge = minAge; }
    public Integer getMaxAge() { return maxAge; }
    public void setMaxAge(Integer maxAge) { this.maxAge = maxAge; }
}
