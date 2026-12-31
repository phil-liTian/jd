package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商家建议模型
 * Shop Suggest Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopSuggestModel {

    /**
     * 编号
     */
    private Long mcShopID;

    /**
     * 名称
     */
    private String name;

    /**
     * CRM 商家ID
     */
    private String crmShopID;
}
