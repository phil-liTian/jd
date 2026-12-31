package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 优惠券投放模型
 * 对应 C#: PutInModel
 */
@Data
@Accessors(chain = true)
@JsonIgnoreProperties(ignoreUnknown = true)
public class PutInModel {

    /** 投放ID */
    @JsonProperty("PutInID")
    private Long putInID;

    /** 卡券规则ID */
    @JsonProperty("CardVoucherRuleID")
    private Long cardVoucherRuleID;

    /** 投放库存 */
    @JsonProperty("StoreCount")
    private Integer storeCount;

    /** 投放库存剩余 */
    @JsonProperty("StoreOverGount")
    private Integer storeOverGount;

    /** 每人最多领取数量 */
    @JsonProperty("EPMaxGet")
    private Integer epMaxGet;

    /** 投放渠道ID */
    @JsonProperty("PutInChannelID")
    private Integer putInChannelID;

    /** 第三方ID */
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;

    /** 第三方名称 */
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;

    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;

    /** 状态 */
    @JsonProperty("Status")
    private Integer status;
}
