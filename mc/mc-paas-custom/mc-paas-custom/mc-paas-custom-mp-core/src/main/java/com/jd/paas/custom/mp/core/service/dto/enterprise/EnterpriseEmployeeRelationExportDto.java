package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import lombok.Data;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业员工关系导出DTO
 */
@Data
public class EnterpriseEmployeeRelationExportDto {
    @ExcelProperty("用户手机号")
    private String mobile;

    @ExcelProperty("用户姓名")
    private String userName;

    @ExcelProperty("员工工号")
    private String employeeNo;

    @ExcelProperty("岗位信息")
    private String position;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd")
    private LocalDate entryTime;

    @ExcelProperty("入职时间")
    private String entryTimeStr;

    @ExcelProperty("关系状态")
    private String relationStatusDesc;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ExcelProperty("绑定时间")
    private String createTimeStr;
}
