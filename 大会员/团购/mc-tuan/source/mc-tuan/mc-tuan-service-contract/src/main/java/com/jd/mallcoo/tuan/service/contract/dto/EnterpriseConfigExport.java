package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class EnterpriseConfigExport {
    @ExcelProperty("ID")
    private String id;

    @ExcelProperty("配置名称")
    private String name;

    @ExcelProperty("展示开始时间")
    private String showBeginTimeDesc;

    @ExcelProperty("展示结束时间")
    private String showEndTimeDesc;

    @ExcelProperty("状态")
    private String statusDesc;

    @ExcelProperty("操作人")
    private String updator;

    @ExcelProperty("操作时间")
    private String updateTime;
}
