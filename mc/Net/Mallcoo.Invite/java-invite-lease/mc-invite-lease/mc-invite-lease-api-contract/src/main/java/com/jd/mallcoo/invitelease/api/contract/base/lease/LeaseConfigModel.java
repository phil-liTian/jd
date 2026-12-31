package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借配置模型")
public class LeaseConfigModel {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("IsOnlyReservation")
    @Schema(description = "仅预约")
    private boolean isOnlyReservation;

    @JsonProperty("LeaseCountLimit")
    @Schema(description = "单人租借物品总数")
    private Integer leaseCountLimit;

    @JsonProperty("DeliveryDeadline")
    @Schema(description = "提货期限(小时)")
    private double deliveryDeadline;

    @JsonProperty("IsInventoryReminder")
    @Schema(description = "租借物品库存提醒")
    private boolean isInventoryReminder;

    @JsonProperty("InventoryLowNum")
    @Schema(description = "低库存数")
    private Integer inventoryLowNum;

    @JsonProperty("Address")
    @Schema(description = "领取地点")
    private String address;

    @JsonProperty("Info")
    @Schema(description = "租借须知")
    private String info;

    @JsonProperty("ServiceTel")
    @Schema(description = "客服电话")
    private String serviceTel;

    @JsonProperty("IsOpenProtocol")
    @Schema(description = "是否开启必读")
    private boolean isOpenProtocol;

    @JsonProperty("LeaseProtocol")
    @Schema(description = "物品租借协议")
    private String leaseProtocol;

    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换现金比例 1元=100积分默认")
    private Integer bonusExchange;
}