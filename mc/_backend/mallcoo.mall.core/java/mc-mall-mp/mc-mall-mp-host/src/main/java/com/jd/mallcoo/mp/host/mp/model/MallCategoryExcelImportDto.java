package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 业态Excel导入DTO（一级业态）
 * 表头: Name, Color, Order
 */
@Data
public class MallCategoryExcelImportDto {

    @ExcelProperty(value = "Name", index = 0)
    private String name;

    @ExcelProperty(value = "Color", index = 1)
    private String color;

    @ExcelProperty(value = "Order", index = 2)
    private Integer order;
}