package com.jd.mallcoo.tuan.service.contract.dto;

import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

@Data
public class OrderExport {

    @ExcelProperty("订单单号")
    private String id;

    @ExcelProperty("支付单号")
    private String payOrderId;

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

    @ExcelProperty("用户Id")
    private String userId;

    @ExcelProperty("手机号")
    private String userMobile;

    @ExcelProperty("下单时间")
    private String createTime;

    @ExcelProperty("买家留言")
    private String buyerMessage;

    @ExcelProperty("团购价(元)")
    private String tuanPrice;

    @ExcelProperty("购买数量")
    private String buyCount;

    @ExcelProperty("小计")
    private String totalAmount;

    @ExcelProperty("会员等级优惠(元)")
    private String memberLevelDiscount;

    @ExcelProperty("拼单优惠")
    private String groupDiscount;

    @ExcelProperty("支付积分")
    private String usedScore;

    @ExcelProperty("积分抵扣(元)")
    private String scorePrice;

    @ExcelProperty("实付金额(元)")
    private String payCash;

    @ExcelProperty("支付时间")
    private String payTime;

    @ExcelProperty("支付渠道")
    private String channelDesc;

    @ExcelProperty("支付状态")
    private String orderStatusDesc;

    @ExcelProperty("发券状态")
    private String sendCouponStatusDesc;

    @ExcelProperty("发券数量")
    private String sendCouponDesc;

    @ExcelProperty("分账状态")
    private String shareStatusDesc;

    @ExcelProperty("扣积分状态")
    private String scoreStatusDesc;

    @ExcelProperty("拼单状态")
    private String groupStatusDesc;

    @ExcelProperty("是否有退款")
    private String refundDesc;

    @ExcelProperty("已退款金额(元)")
    private String refundCash;

    @ExcelProperty("已退还积分")
    private String returnScore;
}
