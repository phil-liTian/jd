package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 商场导出DTO
 * 用于Excel导出
 */
@Data
public class MallExportDto {

    @ExcelProperty("商场ID")
    private Long id;

    @ExcelProperty("商场名称")
    private String name;

    @ExcelProperty("英文名称")
    private String enName;

    @ExcelProperty("地址")
    private String address;

    @ExcelProperty("城市")
    private String city;

    @ExcelProperty("区县")
    private String district;

    @ExcelProperty("电话")
    private String telphone;

    @ExcelProperty("经度")
    private Double longitude;

    @ExcelProperty("纬度")
    private Double latitude;

    @ExcelProperty("Logo")
    private String logo;

    @ExcelProperty("状态")
    private String status;

    @ExcelProperty("是否上线")
    private String online;

    @ExcelProperty("商场类型")
    private Integer mallType;

    @ExcelProperty("创建时间")
    private String createTime;

    @ExcelProperty("更新时间")
    private String updateTime;

    @ExcelProperty("描述")
    private String desc;
}
