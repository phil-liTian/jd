package com.jd.mallcoo.open.api.web.model.shop.v1;

import com.jd.mallcoo.open.api.web.enums.ShopMode;
import com.jd.mallcoo.open.api.web.enums.ShopType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 按商场获取商家模型
 * Shop Model By Mall
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopModelByMall {

    /**
     * 猫酷商家ID
     */
    private Long shopID;

    /**
     * 名称
     */
    private String shopName;

    /**
     * Logo图片
     */
    private String logo;

    /**
     * 商家类型
     */
    private ShopType shopType;

    /**
     * 业态ID 一级
     */
    private Integer commercialTypeID;

    /**
     * 业态名称 二级
     */
    private String subCommercialTypeName;

    /**
     * 商户模式
     */
    private ShopMode shopMode;
}
