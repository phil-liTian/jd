package com.jd.mallcoo.custom.mp.contract.dto.xtd.shop;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 一级业态增值服务导入 Excel 行 DTO
 * 列结构：一级业态ID、增值服务（多个用英文逗号隔开）、备注（结果回填）
 */
public class ShopCategoryValueServicesExcelDto {

    /**
     * 一级业态ID（对应 ShopCategory.CategoryID）
     */
    @ExcelProperty("一级业态ID")
    @JsonProperty("CategoryID")
    private String categoryId;

    /**
     * 增值服务（多个用英文逗号隔开）
     */
    @ExcelProperty("增值服务")
    @JsonProperty("ValueServices")
    private String valueServices;

    /**
     * 备注（导入结果/失败原因回填）
     */
    @ExcelProperty("备注")
    @JsonProperty("Remarks")
    private String remarks;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getValueServices() {
        return valueServices;
    }

    public void setValueServices(String valueServices) {
        this.valueServices = valueServices;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}