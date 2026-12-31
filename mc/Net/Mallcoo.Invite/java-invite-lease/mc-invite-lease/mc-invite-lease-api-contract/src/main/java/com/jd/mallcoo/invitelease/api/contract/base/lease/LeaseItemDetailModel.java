package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借物品详情模型")
public class LeaseItemDetailModel extends LeaseItemModel {

    @JsonProperty("ServiceCharge")
    @Schema(description = "使用费配置")
    private ServiceChargeModel serviceCharge;

    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "是否开启积分兑换")
    private boolean isOpenBonusExchange;

    @JsonProperty("BonusExchange")
    @Schema(description = "积分兑换比例")
    private Integer bonusExchange;

    @JsonProperty("UseTime")
    @Schema(description = "使用时间")
    private String useTime;

    @JsonProperty("OverTime")
    @Schema(description = "超时时间")
    private String overTime;
}