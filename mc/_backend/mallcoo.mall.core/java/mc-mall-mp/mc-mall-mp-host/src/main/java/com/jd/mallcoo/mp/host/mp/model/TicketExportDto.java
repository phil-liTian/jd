package com.jd.mallcoo.mp.host.mp.model;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * 排号导出 DTO
 * 用于 Excel 导出
 */
@Data
public class TicketExportDto {

    @ExcelProperty("订单单号")
    private String shopTicketID;

    @ExcelProperty("商户ID")
    private String shopID;

    @ExcelProperty("商户名称")
    private String shopName;

    @ExcelProperty("用户ID")
    private String userID;

    @ExcelProperty("手机号")
    private String mobile;

    @ExcelProperty("排号时间")
    private String ticketDate;

    @ExcelProperty("支付积分")
    private String bonus;

    @ExcelProperty("订单状态")
    private String orderStatus;

    @ExcelProperty("是否返还积分")
    private String isCancelReturnBonus;

    @ExcelProperty("排号人数")
    private String peopleNum;

    @ExcelProperty("返还原因")
    private String revertRemark;

    @ExcelProperty("排号类型")
    private String queueType;
}
