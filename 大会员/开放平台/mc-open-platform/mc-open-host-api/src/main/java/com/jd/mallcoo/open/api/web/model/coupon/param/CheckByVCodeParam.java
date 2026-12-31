package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券核销检查接口[入参]
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckByVCodeParam {

    /**
     * 券码【必填】
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 猫酷核销商户ID【选填】 【商户核销三选一】
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户编号【选填】 【商户核销三选一】
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户编号【选填】 【商户核销三选一】
     */
    @JsonProperty("DevShopID")
    private String devShopID;
}
