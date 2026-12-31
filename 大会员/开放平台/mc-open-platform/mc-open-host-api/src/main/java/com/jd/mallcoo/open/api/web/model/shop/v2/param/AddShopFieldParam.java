package com.jd.mallcoo.open.api.web.model.shop.v2.param;

import com.jd.mallcoo.open.api.web.enums.OperatingStatus;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.enums.ShopMode;
import com.jd.mallcoo.open.api.web.enums.ShopType;
import com.jd.mallcoo.open.api.web.enums.Status;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 新增商家字段参数
 * Add Shop Field Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AddShopFieldParam {

    /**
     * 该商户在本开发者中的唯一编号
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 商户名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 补充名称(门店名称)(别名)
     */
    @JsonProperty("SecondaryName")
    private String secondaryName;

    /**
     * 快速查询号
     */
    @JsonProperty("SearchNum")
    private String searchNum;

    /**
     * 拼音
     */
    @JsonProperty("PinYin")
    private String pinYin;

    /**
     * 业态ID 一级
     */
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeID;

    /**
     * 业态ID 二级
     */
    @JsonProperty("SubCommercialTypeID")
    private Integer subCommercialTypeID;

    /**
     * 商户类型
     */
    @JsonProperty("ShopType")
    private ShopType shopType;

    /**
     * 商户模式
     */
    @JsonProperty("ShopMode")
    private ShopMode shopMode;

    /**
     * 商户状态
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 商家楼层
     */
    @JsonProperty("ShopFloorList")
    private List<ShopFloor> shopFloorList;

    /**
     * 面积
     */
    @JsonProperty("Area")
    private Double area;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 商户地址
     */
    @JsonProperty("Address")
    private String address;

    /**
     * Logo
     */
    @JsonProperty("Logo")
    private String logo;

    /**
     * 商户、品牌宣传图片(头图)
     */
    @JsonProperty("Photo")
    private String photo;

    /**
     * 商户电话列表
     */
    @JsonProperty("TelphoneList")
    private List<TelPhone> telphoneList;

    /**
     * 营业时间
     */
    @JsonProperty("BusinessHours")
    private String businessHours;

    /**
     * 街区ID
     */
    @JsonProperty("BlockID")
    private Integer blockID;

    /**
     * 营业状态
     */
    @JsonProperty("OpStatus")
    private OperatingStatus opStatus;

    /**
     * 主数据系统商家id
     */
    @JsonProperty("MainShopID")
    private String mainShopID;

    /**
     * 商家楼层
     * Shop Floor
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class ShopFloor {

        /**
         * 楼层系统id
         */
        @JsonProperty("FloorID")
        private Integer floorID;

        /**
         * 所在楼层
         */
        @JsonProperty("FloorName")
        private String floorName;

        /**
         * 铺位号
         */
        @JsonProperty("DoorNo")
        private String doorNo;
    }

    /**
     * 电话信息
     * Telephone
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class TelPhone {

        /**
         * 号码说明
         */
        @JsonProperty("PhoneRemark")
        private String phoneRemark;

        /**
         * 固定电话号码
         */
        @JsonProperty("Phone")
        private String phone;
    }
}
