package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 卡券规则输出模型
 * 对应 C#: GetCouponRuleList_Out
 */
@Data
@Accessors(chain = true)
@JsonIgnoreProperties(ignoreUnknown = true)
public class CouponRuleOutModel {

    /** 卡券规则ID */
    @JsonProperty("ID")
    private Long id;

    /** 投放ID */
    @JsonProperty("PutInID")
    private Long putInID;

    /** 卡券类型 */
    @JsonProperty("Type")
    private Integer type;

    /** 卡券类型描述 */
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /** 规则编号 */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /** 规则名称 */
    @JsonProperty("Name")
    private String name;

    /** 核销方式 */
    @JsonProperty("Verification")
    private Integer verification;
}
