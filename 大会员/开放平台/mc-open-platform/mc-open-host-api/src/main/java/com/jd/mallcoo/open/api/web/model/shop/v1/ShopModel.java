package com.jd.mallcoo.open.api.web.model.shop.v1;

import com.jd.mallcoo.open.api.web.enums.ShopMode;
import com.jd.mallcoo.open.api.web.enums.ShopOperatingStatus;
import com.jd.mallcoo.open.api.web.enums.ShopType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 商家模型
 * Shop Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopModel {

    /**
     * 猫酷商家ID
     */
    private Long mcShopID;

    /**
     * CRM 商家ID
     */
    private String crmShopID;

    /**
     * 名称
     */
    private String name;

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
     * 业态名称 一级
     */
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    private Integer subCommercialTypeID;

    /**
     * 业态名称 二级
     */
    private String subCommercialTypeName;

    /**
     * 楼层ID
     */
    private Long floorID;

    /**
     * 所在楼层
     */
    private String floorName;

    /**
     * 铺位号
     */
    private String doorNo;

    /**
     * 更新时间
     */
    private Date updateTime;

    /**
     * 商户模式
     */
    private ShopMode shopMode;

    /**
     * 商户是否有活动
     */
    private Boolean hasActivity;

    /**
     * 商户是否有团购
     */
    private Boolean hasGroupon;

    /**
     * 商户是否有活动or优惠
     */
    private Boolean hasPromotion;

    /**
     * 卡优惠内容
     */
    private String promotionInfo;

    /**
     * 街区ID
     */
    private Integer blockID;

    /**
     * 街区名称
     */
    private String blockName;

    /**
     * 主数据系统商家id
     */
    private String mainShopID;

    /**
     * 地址
     */
    private String address;

    /**
     * 营业状态
     */
    private ShopOperatingStatus opStatus;
}
