package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更记录导出DTO
 */
@Data
public class EnterpriseLevelChangeLogExportDto {
    @ExcelProperty("变更前等级")
    private String fromLevelDesc;

    @ExcelProperty("变更后等级")
    private String toLevelDesc;

    @ExcelProperty("变更来源")
    private String changeSourceDesc;

    @ExcelProperty("操作人")
    private String operator;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ExcelProperty("变更时间")
    private String createTimeStr;

    @ExcelProperty("备注")
    private String remark;
}
