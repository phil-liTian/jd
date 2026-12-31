package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "租借物品模型")
public class LeaseItemModel {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "物品名称")
    private String name;

    @JsonProperty("Inventory")
    @Schema(description = "库存")
    private Integer inventory;

    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double amount;

    @JsonProperty("Image")
    @Schema(description = "图片")
    private String image;

    @JsonProperty("LeaseLimit")
    @Schema(description = "单人重复租借数")
    private Integer leaseLimit;

    @JsonProperty("LeaseDateLimit")
    @Schema(description = "租借期限-天")
    private Integer leaseDateLimit;

    @JsonProperty("LeaseTimeLimit")
    @Schema(description = "租借期限-时间 (C# TimeSpan 格式字符串，如 '6.22:00:00' 或 '22:00:00')")
    private String leaseTimeLimit;

    @JsonProperty("count")
    @Schema(description = "该用户借了多少个")
    private Integer count;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("NearTime")
    @Schema(description = "最近时间")
    private String nearTime;

    @JsonProperty("DateLimitType")
    @Schema(description = "物品租借期限类型")
    private Integer dateLimitType;

    @JsonProperty("LeaseTimeLimitEF")
    @Schema(description = "租借期限-小时")
    private Double leaseTimeLimitEF;

    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分兑换")
    private boolean isOpenBonusExchange;

    @JsonProperty("ServiceCharge")
    @Schema(description = "使用费配置")
    private ServiceChargeModel serviceCharge;

    @JsonProperty("CardTypeID")
    @Schema(description = "会员卡样ID")
    private Long cardTypeID;

    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例")
    private Integer bonusExchange;

    @JsonProperty("ItemRemark")
    @Schema(description = "物品备注")
    private String itemRemark;

    @JsonProperty("OverTimeMoney")
    @Schema(description = "元/小时，不足半小时不收费")
    private Double overTimeMoney;

    @JsonProperty("StockAddressList")
    @Schema(description = "库存分配")
    private List<StockAddressModel> stockAddressList;

    @JsonProperty("IsForVIP")
    @Schema(description = "判断当前会员是否可以专享")
    private boolean isForVIP;

    @JsonProperty("IsOpenMemberCardConfig")
    @Schema(description = "是否开启会员专享配置")
    private boolean isOpenMemberCardConfig;

    @JsonProperty("MemberCardConfigList")
    @Schema(description = "会员专享 卡等级配置")
    private List<MemberCardConfigModel> memberCardConfigList;

    @JsonProperty("UpgradeUrl")
    @Schema(description = "引导升级页地址")
    private String upgradeUrl;

    @JsonProperty("CardLevelCostList")
    @Schema(description = "押金 使用费 卡级名称")
    private List<CardLevelCostModel> cardLevelCostList;
}