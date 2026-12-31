package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过猫酷会员卡号查询可以使用的券接口[入参]
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetCanUseByMallCardNoParam {

    /**
     * 猫酷会员卡号【必填】
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 券类型【选填】
     */
    @JsonProperty("CouponType")
    private Integer couponType;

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

    /**
     * 每页显示数据的数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @JsonProperty("MinID")
    private Long minID = 0L;
}
