package com.jd.mallcoo.open.api.web.model.shop.v1.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 更新商家字段参数
 * Update Shop Field Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UpdateShopFieldParam {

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

    /**
     * 商户名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 商户编号
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 面积
     */
    @JsonProperty("Area")
    private Double area;
}
