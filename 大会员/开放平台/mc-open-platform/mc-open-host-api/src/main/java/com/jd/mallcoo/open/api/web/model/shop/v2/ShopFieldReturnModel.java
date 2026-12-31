package com.jd.mallcoo.open.api.web.model.shop.v2;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商家字段返回模型
 * Shop Field Return Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopFieldReturnModel {

    /**
     * 商户ID
     */
    private Long mcShopID;

    /**
     * 商家编号
     */
    private String crmShopID;
}
