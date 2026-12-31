package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 业态Excel导入DTO（二级业态）
 * 表头: ParentID(父业态名称), Name, Order
 */
@Data
public class MallCategorySubExcelImportDto {

    @ExcelProperty(value = "ParentID", index = 0)
    private String parentName;

    @ExcelProperty(value = "Name", index = 1)
    private String name;

    @ExcelProperty(value = "Order", index = 2)
    private Integer order;
}