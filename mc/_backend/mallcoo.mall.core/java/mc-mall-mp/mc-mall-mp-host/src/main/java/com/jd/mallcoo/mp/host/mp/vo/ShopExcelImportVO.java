package com.jd.mallcoo.mp.host.mp.vo;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 商户Excel导入VO
 * 用于Excel批量更新商户信息
 */
@Data
public class ShopExcelImportVO {

    @ExcelProperty(index = 0)
    private Long id;

    @ExcelProperty(index = 1)
    private String shopType;

    @ExcelProperty(index = 2)
    private String name;

    @ExcelProperty(index = 3)
    private String secondaryName;

    // 地图楼层功能暂停：街区及楼层铺位号列已从模板移除，后续字段下标前移
    // @ExcelProperty(index = 4)
    // private String floorDoorNo;

    @ExcelProperty(index = 4)
    private String commercialTypeName;

    @ExcelProperty(index = 5)
    private String subCommercialTypeName;

    @ExcelProperty(index = 6)
    private String perCost;

    @ExcelProperty(index = 7)
    private String telphoneList;

    @ExcelProperty(index = 8)
    private String promotionInfo;

    @ExcelProperty(index = 9)
    private String promotionEndTime;

    @ExcelProperty(index = 10)
    private String opStatus;

    @ExcelProperty(index = 11)
    private String businessHours;

    @ExcelProperty(index = 12)
    private String desc;

    @ExcelProperty(index = 13)
    private String shopCode;

    @ExcelProperty(index = 14)
    private String address;

    @ExcelProperty(index = 15)
    private String searchNum;

    @ExcelProperty(index = 16)
    private String passwordForVerify;

    @ExcelProperty(index = 17)
    private String area;

    @ExcelProperty(index = 18)
    private String tagList;

    @ExcelProperty(index = 19)
    private String corner;

    @ExcelProperty(index = 20)
    private String conerColor;

    @ExcelProperty(index = 21)
    private String praiseSum;

    @ExcelProperty(index = 22)
    private String rank;

    @ExcelProperty(index = 23)
    private String mainID;
}
