package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业档案导出DTO
 */
@Data
public class EnterpriseExportDto {
    @ExcelProperty("企业名称")
    private String enterpriseName;

    @ExcelProperty("统一社会信用代码")
    private String creditCode;

    @ExcelProperty("行业类型")
    private String industryType;

    @ExcelProperty("企业等级")
    private String enterpriseLevelDesc;

    @ExcelProperty("签约状态")
    private String signStatusDesc;

    @ExcelProperty("在职员工数")
    private Integer activeEmployeeCount;

    @ExcelProperty("档案状态")
    private String archiveStatusDesc;

    @ExcelProperty("是否黑名单")
    private String blackFlagDesc;

    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    @ExcelProperty("最后更新时间")
    private String updateTimeStr;
}
