package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借订单模型")
public class LeaseOrdersModel {

    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("LID")
    @Schema(description = "物品ID")
    private Long lID;

    @JsonProperty("LName")
    @Schema(description = "物品名称")
    private String lName;

    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    @JsonProperty("CardNo")
    @Schema(description = "会员卡号")
    private String cardNo;

    @JsonProperty("Num")
    @Schema(description = "租借数量")
    private Integer num;

    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double amount;

    @JsonProperty("ReservationTime")
    @Schema(description = "预约时间")
    private String reservationTime;

    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private String payTime;

    @JsonProperty("LeaseTime")
    @Schema(description = "租借时间")
    private String leaseTime;

    @JsonProperty("RemandTime")
    @Schema(description = "归还时间")
    private String remandTime;

    @JsonProperty("PayType")
    @Schema(description = "支付方式")
    private Integer payType;

    @JsonProperty("PayOrderID")
    @Schema(description = "支付单ID")
    private String payOrderID;

    @JsonProperty("PaymentPlatformTradeNo")
    @Schema(description = "支付平台交易号")
    private String paymentPlatformTradeNo;

    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer status;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private String createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "修改时间")
    private String updateTime;

    @JsonProperty("PayEndTime")
    @Schema(description = "支付结束时间")
    private String payEndTime;

    @JsonProperty("OverdueInfo")
    @Schema(description = "逾期提示信息")
    private String overdueInfo;

    @JsonProperty("RemandLimitTime")
    @Schema(description = "限制归还时间")
    private String remandLimitTime;

    @JsonProperty("ServiceCharge")
    @Schema(description = "使用费配置")
    private ServiceChargeModel serviceCharge;

    @JsonProperty("ReceivekAddress")
    @Schema(description = "领取点配置")
    private StockAddressModel receivekAddress;

    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分支付")
    private boolean isOpenBonusExchange;

    @JsonProperty("OverTimeMoney")
    @Schema(description = "超时费用")
    private Double overTimeMoney;

    @JsonProperty("UFUseBonus")
    @Schema(description = "使用费抵扣积分")
    private Double uFUseBonus;

    @JsonProperty("UFAmount")
    @Schema(description = "使用费")
    private Double uFAmount;

    @JsonProperty("LImage")
    @Schema(description = "物品图片")
    private String lImage;

    @JsonProperty("TotalMoney")
    @Schema(description = "总费用 使用费+超时费")
    private Double totalMoney;

    @JsonProperty("TotalUseBonus")
    @Schema(description = "总费用：可用积分")
    private Double totalUseBonus;

    @JsonProperty("TotalUseMoney")
    @Schema(description = "总费用：扣除积分后费用")
    private Double totalUseMoney;

    @JsonProperty("UseMoney")
    @Schema(description = "使用费")
    private Double useMoney;

    @JsonProperty("OverMoney")
    @Schema(description = "超时费")
    private Double overMoney;

    @JsonProperty("UseTime")
    @Schema(description = "使用时长")
    private Double useTime;

    @JsonProperty("OverTime")
    @Schema(description = "超时时长")
    private Double overTime;

    @JsonProperty("UFCreateTime")
    @Schema(description = "使用费创建时间")
    private String uFCreateTime;

    @JsonProperty("UFStatus")
    @Schema(description = "使用费支付单状态")
    private Integer uFStatus;

    @JsonProperty("UFPayOrderID")
    @Schema(description = "使用费支付单ID")
    private String uFPayOrderID;

    @JsonProperty("UFPayEndTime")
    @Schema(description = "使用费支付结束时间")
    private String uFPayEndTime;

    @JsonProperty("RemandAddress")
    @Schema(description = "归还地点")
    private StockAddressModel remandAddress;
}