package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;

@Schema(description = "MP 员工分页查询条件")
public class MpEmployeeQuery {

    @Schema(description = "页码，从 1 开始", example = "1")
    private int page = 1;

    @Schema(description = "每页条数", example = "5")
    private int size = 5;

    @Schema(description = "姓名（模糊匹配）", example = "李")
    private String name;

    @Schema(description = "部门", example = "产品部")
    private String department;

    @Schema(description = "最低薪资", example = "10000")
    private BigDecimal minSalary;

    @Schema(description = "最高薪资", example = "30000")
    private BigDecimal maxSalary;

    public int getPage() { return page; }
    public void setPage(int page) { this.page = page; }
    public int getSize() { return size; }
    public void setSize(int size) { this.size = size; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public BigDecimal getMinSalary() { return minSalary; }
    public void setMinSalary(BigDecimal minSalary) { this.minSalary = minSalary; }
    public BigDecimal getMaxSalary() { return maxSalary; }
    public void setMaxSalary(BigDecimal maxSalary) { this.maxSalary = maxSalary; }
}
