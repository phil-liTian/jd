package com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 实体
 */
@Data
@Schema(description = "根据券ID或VCode获取其对应的所有生命周期的列表 实体")
public class GetListByIDOrVCode_Out {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;


    @JsonProperty("OperatMallID")
    @Schema(description = "操作商场ID【变更券生命的商场ID】")
    public long operatMallID;


    @JsonProperty("OperatMallName")
    @Schema(description = "操作商场名称【变更券生命的商场名称】 注：核销时此列一定要传值")
    public String operatMallName;

    /**
     * 商户ID（没值是0）
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID（没值是0）")
    private Long shopID;

    /**
     * 商户Name
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户Name")
    private String shopName;

    /**
     * 操作方
     */
    @JsonProperty("OperationType")
    @Schema(description = "操作方")
    private int operationType;

    /**
     * 卡券模板ID（新增）
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID（新增）")
    private Long cardVoucherRuleID;

    /**
     * 卡券ID
     */
    @JsonProperty("CardVoucherInfoID")
    @Schema(description = "卡券ID")
    private Long cardVoucherInfoID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 之前的用户ID
     */
    @JsonProperty("UserIDOld")
    @Schema(description = "之前的用户ID")
    private Long userIDOld;

    /**
     * 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
     */
    @JsonProperty("CancelTypeList")
    @Schema(description = "撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）")
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @JsonProperty("CancelDesc")
    @Schema(description = "撤销核销原因描述")
    private String cancelDesc;

    /**
     * 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
     */
    @JsonProperty("ChangeType")
    @Schema(description = "变更类型 领取/核销/过期/撤销核销/退回/冻结/删除")
    private int changeType;

    /**
     * 变更时间
     */
    @JsonProperty("ChangeTime")
    @Schema(description = "变更时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime changeTime;

    /**
     * 变更渠道
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "变更渠道")
    private int changeChannel;

    /**
     * 变更人ID
     */
    @JsonProperty("ChangePeopleID")
    @Schema(description = "变更人ID")
    private Long changePeopleID;

    /**
     * 变更人
     */
    @JsonProperty("ChangePeople")
    @Schema(description = "变更人")
    private String changePeople;

    /**
     * 变更平台 Web/IOS/Adnroid
     */
    @JsonProperty("ChangePlatform")
    @Schema(description = "变更平台 Web/IOS/Adnroid")
    private int changePlatform;
}
