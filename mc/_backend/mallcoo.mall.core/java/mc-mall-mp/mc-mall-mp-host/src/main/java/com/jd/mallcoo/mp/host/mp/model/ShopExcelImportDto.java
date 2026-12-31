package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 商户Excel导入DTO
 * 用于批量导入更新商户信息
 */
@Data
public class ShopExcelImportDto {

    @ExcelProperty(index = 0)
    private String shopType;

    @ExcelProperty(index = 1)
    private String name;

    @ExcelProperty(index = 2)
    private String secondaryName;

    // 地图楼层功能暂停：街区及楼层铺位号列已从模板移除，后续字段下标前移
    // @ExcelProperty(index = 3)
    // private String floorDoorNo;

    @ExcelProperty(index = 3)
    private String commercialTypeName;

    @ExcelProperty(index = 4)
    private String subCommercialTypeName;

    @ExcelProperty(index = 5)
    private Integer perCost;

    @ExcelProperty(index = 6)
    private String telphoneList;

    @ExcelProperty(index = 7)
    private String promotionInfo;

    @ExcelProperty(index = 8)
    private String promotionEndTime;

    @ExcelProperty(index = 9)
    private String opStatus;

    @ExcelProperty(index = 10)
    private String businessHours;

    @ExcelProperty(index = 11)
    private String desc;

    @ExcelProperty(index = 12)
    private String shopCode;

    @ExcelProperty(index = 13)
    private String address;

    @ExcelProperty(index = 14)
    private String searchNum;

    @ExcelProperty(index = 15)
    private String passwordForVerify;

    @ExcelProperty(index = 16)
    private Double area;

    @ExcelProperty(index = 17)
    private String tagList;

    @ExcelProperty(index = 18)
    private String corner;

    @ExcelProperty(index = 19)
    private String cornerColor;

    @ExcelProperty(index = 20)
    private Integer praiseSum;

    @ExcelProperty(index = 21)
    private Integer rank;

    @ExcelProperty(index = 22)
    private String mainID;
}
