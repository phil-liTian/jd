package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取扣减积分记录参数
 */
@Data
public class GetDeductScoreRecordParam {
    /**
     * 扣减方 1:商场 2:商户
     */
    @JsonProperty("Deduction")
    private Integer deduction;

    /**
     * 猫酷商户ID
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户ID
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;
}
