package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 第三方商户信息模型
 * Third Party Shop List Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ThirdPartyShopListModel {

    /**
     * 该商户在猫酷系统中的唯一编号
     */
    private Long mcShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号
     */
    private String crmShopID;

    /**
     * 第三方平台信息列表
     */
    private List<ThirdPlatform> thirdPlatformList;

    /**
     * 第三方开发者信息列表
     */
    private List<ThirdDev> thirdDevList;
}

/**
 * 第三方平台信息
 * Third Platform
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
class ThirdPlatform {

    /**
     * 第三方平台ID
     */
    private String ptfID;

    /**
     * 第三方平台商户ID
     */
    private String ptfShopID;
}

/**
 * 第三方开发者信息
 * Third Developer
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
class ThirdDev {

    /**
     * 第三方开发者ID
     */
    private Long devID;

    /**
     * 第三方开发者商户ID
     */
    private String devShopID;
}
