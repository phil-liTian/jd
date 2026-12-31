package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/** 业态导出行。 */
@Data
public class MallCategoryExportRow {
    @ExcelProperty("父业态ID")
    private Long parentId;
    @ExcelProperty("父业态名称")
    private String parentName;
    @ExcelProperty("业态ID")
    private Long code;
    @ExcelProperty("业态名称")
    private String name;
    @ExcelProperty("创建时间")
    private String createTime;
    @ExcelProperty("最后修改")
    private String lastModify;
    @ExcelProperty("状态")
    private String status;
}
