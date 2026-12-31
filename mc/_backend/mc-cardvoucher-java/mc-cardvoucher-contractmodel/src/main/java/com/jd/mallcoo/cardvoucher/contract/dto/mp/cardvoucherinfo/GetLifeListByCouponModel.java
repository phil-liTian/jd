package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 获取券对应的生命周期列表 回参Model
 */
@Data
public class GetLifeListByCouponModel {

    /**
     * 操作人类型描述
     */
    @JsonProperty("ChangePeopleTypeDesc")
    @Schema(description = "操作人类型描述")
    private String changePeopleTypeDesc;

    /**
     * 商户Name
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户Name")
    private String shopName;

    /**
     * 变更类型描述
     */
    @JsonProperty("ChangeTypeDesc")
    @Schema(description = "变更类型描述")
    private String changeTypeDesc;

    /**
     * 变更时间
     */
    @JsonProperty("ChangeTime")
    @Schema(description = "变更时间")
    private LocalDateTime changeTime;

    /**
     * 变更渠道描述
     */
    @JsonProperty("ChangeChannelDesc")
    @Schema(description = "变更渠道描述")
    private String changeChannelDesc;

    /**
     * 变更人名称
     */
    @JsonProperty("ChangePeople")
    @Schema(description = "变更人名称")
    private String changePeople;

    /**
     * 操作商场ID【变更券生命的商场ID】
     */
    @JsonProperty("OperatMallID")
    @Schema(description = "操作商场ID【变更券生命的商场ID】")
    private Long operatMallID;

    /**
     * 操作商场名称【变更券生命的商场名称】
     * 注：核销时此列一定要传值
     */
    @JsonProperty("OperatMallName")
    @Schema(description = "操作商场名称【变更券生命的商场名称】")
    private String operatMallName;
}
