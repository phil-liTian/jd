package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 投放点导出DTO(V1版本)
 * 用于exportLocationListV1和exportInputedLocation
 */
@Data
public class LocationExportSimpleDto {

    @ExcelProperty("投放点/人员名单")
    private String location;

    public LocationExportSimpleDto() {
    }

    public LocationExportSimpleDto(String location) {
        this.location = location;
    }
}
