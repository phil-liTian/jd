package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class ShareOrderExport {

    @ExcelProperty("券模板编号")
    private String couponRuleNo;

    @ExcelProperty("券名称")
    private String couponName;

    @ExcelProperty("订单编号")
    private String tuanOrderId;

    @ExcelProperty("团购分账单号")
    private String tuanShareOrderId;

    @ExcelProperty("订单名称")
    private String orderName;

    @ExcelProperty("团购ID")
    private Long tuanId;

    @ExcelProperty("用户名")
    private String nickName;

    @ExcelProperty("用户Id")
    private Long userId;

    @ExcelProperty("手机号")
    private String userMobile;

    @ExcelProperty("下单时间")
    private String orderTimeDesc;

    @ExcelProperty("支付时间")
    private String payTimeDesc;

    @ExcelProperty("分账完成时间")
    private String shareSuccessTimeDesc;

    @ExcelProperty("券单价（元）")
    private String couponAmountFaceValue;

    @ExcelProperty("商场抽佣比例")
    private String mallCommissionRateDesc;

    @ExcelProperty("商场抽佣金额（元）")
    private String mallCommissionAmountFaceValue;

    @ExcelProperty("商户分账（元）")
    private String shareAmountFaceValue;

    @ExcelProperty("分账方名称")
    private String sharePayeeName;

    @ExcelProperty("分账状态")
    private String shareStatusDesc;

    @ExcelProperty("是否可提现")
    private String withdrawStatusDesc;

    @ExcelProperty("券状态")
    private String couponStatusDesc;

    @ExcelProperty("是否退款")
    private String refundDesc;
}
