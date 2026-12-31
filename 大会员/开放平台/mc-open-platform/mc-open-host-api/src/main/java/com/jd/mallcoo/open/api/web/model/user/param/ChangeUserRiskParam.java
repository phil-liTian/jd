package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 修改用户风险类型参数
 */
@Data
public class ChangeUserRiskParam {
    /**
     * 第三方CRM关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 风险类型 1：黑名单，2：白名单
     */
    @JsonProperty("RiskType")
    private Integer riskType;
}
