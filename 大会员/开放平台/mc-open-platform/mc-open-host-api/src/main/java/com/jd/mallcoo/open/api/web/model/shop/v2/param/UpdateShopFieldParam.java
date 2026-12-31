package com.jd.mallcoo.open.api.web.model.shop.v2.param;

import com.jd.mallcoo.open.api.web.enums.ShopMode;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.enums.ShopType;
import com.jd.mallcoo.open.api.web.enums.Status;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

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
     * 补充名称(门店名称)(别名)
     */
    @JsonProperty("SecondaryName")
    private String secondaryName;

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
    private Status status;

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
     * 商户楼层列表
     */
    @JsonProperty("ShopFloorList")
    private List<AddShopFieldParam.ShopFloor> shopFloorList;

    /**
     * 商户电话列表
     */
    @JsonProperty("TelphoneList")
    private List<AddShopFieldParam.TelPhone> telphoneList;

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
     * 主数据系统商家id
     */
    @JsonProperty("MainShopID")
    private String mainShopID;

    /**
     * 商户编号
     */
    @JsonProperty("ShopCode")
    private String shopCode;
}
