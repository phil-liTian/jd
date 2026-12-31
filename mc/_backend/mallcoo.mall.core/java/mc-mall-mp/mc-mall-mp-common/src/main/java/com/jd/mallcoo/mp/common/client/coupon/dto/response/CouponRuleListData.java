package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 卡券规则列表返回数据
 * 对应 C#: GetCouponRuleListResult.Data
 */
@Data
@JsonIgnoreProperties(ignoreUnknown = true)
public class CouponRuleListData {

    /** 卡券规则输出列表 */
    @JsonProperty("GetCouponRuleOutList")
    private List<CouponRuleOutModel> couponRuleOutList;
}
