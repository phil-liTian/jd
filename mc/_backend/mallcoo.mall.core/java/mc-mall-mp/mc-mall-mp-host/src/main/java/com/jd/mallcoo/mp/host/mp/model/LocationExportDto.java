package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 投放点导出DTO
 * 用于exportLocationList方法导出投放点列表
 */
@Data
public class LocationExportDto {

    @ExcelProperty("投放点/人员名单")
    private String location;

    @ExcelProperty("中间页Url")
    private String transferUrl;

    public LocationExportDto() {
    }

    public LocationExportDto(String location, String transferUrl) {
        this.location = location;
        this.transferUrl = transferUrl;
    }
}
