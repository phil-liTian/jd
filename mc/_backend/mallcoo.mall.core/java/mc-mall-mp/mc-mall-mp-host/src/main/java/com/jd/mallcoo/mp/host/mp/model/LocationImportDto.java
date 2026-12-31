package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 投放点导入DTO
 * 用于uploadV1方法读取Excel
 */
@Data
public class LocationImportDto {

    @ExcelProperty("投放点/人员名单")
    private String location;
}
