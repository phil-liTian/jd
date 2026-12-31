package com.jd.paas.custom.mp.core.service.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 10:35
 * @Desc 导入对象
 */
@Data
public class BatchVerifyImportDto {

    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    private String mobile;
}
