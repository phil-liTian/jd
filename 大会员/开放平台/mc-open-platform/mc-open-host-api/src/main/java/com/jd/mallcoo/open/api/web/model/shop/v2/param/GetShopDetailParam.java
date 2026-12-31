package com.jd.mallcoo.open.api.web.model.shop.v2.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取商家详情参数
 * Get Shop Detail Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetShopDetailParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商家ID
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
     */
    @JsonProperty("DevShopID")
    private String devShopID;
}
