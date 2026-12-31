package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class RefundOrderExport {
    @ExcelProperty("订单单号")
    private String orderId;

    @ExcelProperty("退款单号")
    private String id;

    @ExcelProperty("团购类型")
    private String tuanType;

    @ExcelProperty("团购ID")
    private String tuanId;

    @ExcelProperty("订单名称")
    private String tuanName;

    @ExcelProperty("团购分类")
    private String tuanCategoryName;

    @ExcelProperty("用户名")
    private String nickName;

    @ExcelProperty("手机号")
    private String userMobile;

    @ExcelProperty("申请时间")
    private String applyTime;

    @ExcelProperty("退款金额(元)")
    private String cash;

    @ExcelProperty("退还积分")
    private String score;

    @ExcelProperty("退积分状态")
    private String scoreRefundStatusDesc;

    @ExcelProperty("退金额状态")
    private String cashRefundStatusDesc;

    @ExcelProperty("退款时间")
    private String refundTime;

    @ExcelProperty("退款渠道")
    private String channelDesc;

    @ExcelProperty("状态")
    private String refundStatus;

    @ExcelProperty("审批人账号")
    private String auditUser;

    @ExcelProperty("退款原因")
    private String refundReason;

    @ExcelProperty("支付中心退款单号")
    private String refundNumber;
}
