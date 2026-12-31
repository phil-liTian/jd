package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "支付租借物品信息模型")
public class PayLeaseItemInfoModel {

    @JsonProperty("ServiceCharge")
    @Schema(description = "使用费配置")
    private ServiceChargeModel serviceCharge;

    @JsonProperty("OverMoney")
    @Schema(description = "超时费")
    private Double overMoney;

    @JsonProperty("UseMoney")
    @Schema(description = "使用费")
    private Double useMoney;

    @JsonProperty("AvailableMoney")
    @Schema(description = "可用金额")
    private Double availableMoney;

    @JsonProperty("AvailableBonus")
    @Schema(description = "可用积分")
    private Double availableBonus;

    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分兑换")
    private boolean isOpenBonusExchange;

    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例")
    private Integer bonusExchange;

    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer status;

    @JsonProperty("UseTime")
    @Schema(description = "使用时间")
    private Double useTime;

    @JsonProperty("OverTime")
    @Schema(description = "超时时间")
    private Double overTime;

    @JsonProperty("OverTimeMoney")
    @Schema(description = "元/半小时，不足半小时不收费")
    private Double overTimeMoney;

    @JsonProperty("TotleBonus")
    @Schema(description = "总积分")
    private Double totleBonus;

    @JsonProperty("UseStartTime")
    @Schema(description = "使用开始时间")
    private String useStartTime;

    @JsonProperty("UseEndTime")
    @Schema(description = "使用结束时间")
    private String useEndTime;

    @JsonProperty("LID")
    @Schema(description = "物品ID")
    private Long lID;

    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double amount;

    @JsonProperty("Num")
    @Schema(description = "数量")
    private Integer num;

    @JsonProperty("TotalMoney")
    @Schema(description = "总费用")
    private Double totalMoney;

    @JsonProperty("TotalUseBonus")
    @Schema(description = "总费用：可用积分")
    private Double totalUseBonus;

    @JsonProperty("TotalUseMoney")
    @Schema(description = "总费用：扣除积分后费用")
    private Double totalUseMoney;

    @JsonProperty("LName")
    @Schema(description = "物品名称")
    private String lName;

    @JsonProperty("LImage")
    @Schema(description = "物品图片")
    private String lImage;

    @JsonProperty("OrderNo")
    @Schema(description = "订单编号")
    private String orderNo;

    @JsonProperty("ReceivekAddress")
    @Schema(description = "领取点配置")
    private StockAddressModel receivekAddress;

    @JsonProperty("RemandLimitTime")
    @Schema(description = "限制归还时间")
    private String remandLimitTime;

    @JsonProperty("LeaseTime")
    @Schema(description = "租借时间")
    private String leaseTime;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private String createTime;

    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private String payTime;

    @JsonProperty("ItemRemark")
    @Schema(description = "租借物品说明")
    private String itemRemark;

    @JsonProperty("UFStatus")
    @Schema(description = "支付单状态")
    private Integer uFStatus;

    @JsonProperty("PayOrderID")
    @Schema(description = "支付单ID")
    private String payOrderID;
}