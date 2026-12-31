package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入记录导出DTO
 */
@Data
public class EnterpriseBatchImportRecordExportDto {
    @com.alibaba.excel.annotation.ExcelProperty("创建时间")
    private String createTimeStr;

    @com.alibaba.excel.annotation.ExcelProperty("操作类型")
    private String operateTypeDesc;

    @com.alibaba.excel.annotation.ExcelProperty("文件名称")
    private String fileName;

    @com.alibaba.excel.annotation.ExcelProperty("处理状态")
    private String statusDesc;

    @com.alibaba.excel.annotation.ExcelProperty("已执行条数/总条数")
    private String executedTotal;

    @com.alibaba.excel.annotation.ExcelProperty("异常说明")
    private String errorMsg;

    @com.alibaba.excel.annotation.ExcelProperty("异常数据文件")
    private String failFileName;

    @com.alibaba.excel.annotation.ExcelProperty("创建人")
    private String creator;

    @com.alibaba.excel.annotation.ExcelProperty("最后操作人")
    private String updator;

    @com.alibaba.excel.annotation.ExcelProperty("最后更新时间")
    private String updateTimeStr;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    @ExcelIgnore
    private Integer executedCount;

    @ExcelIgnore
    private Integer totalCount;
}
