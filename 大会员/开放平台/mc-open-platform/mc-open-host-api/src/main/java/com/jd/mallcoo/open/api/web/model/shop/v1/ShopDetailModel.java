package com.jd.mallcoo.open.api.web.model.shop.v1;

import com.jd.mallcoo.open.api.web.enums.ShopOperatingStatus;
import com.jd.mallcoo.open.api.web.enums.ShopType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;
import java.util.List;

/**
 * 商家详情模型
 * Shop Detail Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopDetailModel {

    /**
     * 编号
     */
    private Long id;

    /**
     * 名称
     */
    private String name;

    /**
     * CRM 商家ID
     */
    private String crmShopID;

    /**
     * 图片
     */
    private String photo;

    /**
     * Logo图片
     */
    private String logo;

    /**
     * 商户类型
     */
    private ShopType shopType;

    /**
     * 品牌ID
     */
    private Long brandID;

    /**
     * 品牌
     */
    private String brandName;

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
     * 街区ID
     */
    private Integer blockID;

    /**
     * 街区名称
     */
    private String blockName;

    /**
     * 铺位号
     */
    private String doorNo;

    /**
     * 楼层（跨楼层）
     */
    private List<ShopFloor> shopFloorList;

    /**
     * 人均（￥）
     */
    private Double perCost;

    /**
     * 电话
     */
    private String phone;

    /**
     * 简介
     */
    private String desc;

    /**
     * 卡优惠结束时间
     */
    private Date promotionEndTime;

    /**
     * 卡优惠内容
     */
    private String promotionInfo;

    /**
     * 营业状态
     */
    private ShopOperatingStatus opStatus;

    /**
     * 营业时间
     */
    private String businessHours;

    /**
     * 营业面积
     */
    private Double area;

    /**
     * 地址
     */
    private String address;
}
