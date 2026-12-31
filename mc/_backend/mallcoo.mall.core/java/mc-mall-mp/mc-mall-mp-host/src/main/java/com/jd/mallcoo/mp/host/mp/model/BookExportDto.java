package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 订座导出 DTO
 * 用于 Excel 导出
 */
@Data
public class BookExportDto {

    @ExcelProperty("商户ID")
    private String shopID;

    @ExcelProperty("商户名称")
    private String shopName;

    @ExcelProperty("订单ID")
    private String shopBookID;

    @ExcelProperty("预订人数")
    private String peopleNumber;

    @ExcelProperty("预订时间")
    private String bookingTime;

    @ExcelProperty("订单创建时间")
    private String createTime;

    @ExcelProperty("订单状态")
    private String status;

    @ExcelProperty("用户ID")
    private String uid;

    @ExcelProperty("联系人")
    private String name;

    @ExcelProperty("手机号")
    private String phone;

    @ExcelProperty("联系人性别")
    private String gender;
}
