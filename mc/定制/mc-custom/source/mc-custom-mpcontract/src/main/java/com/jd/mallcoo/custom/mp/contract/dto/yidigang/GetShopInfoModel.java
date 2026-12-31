package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 电商商户信息
 */
public class GetShopInfoModel {

    //region 商户信息
    // 商户ID
    @ApiModelProperty(value = "ShopID")
    private Long shopID;

    //商户名称
    @ApiModelProperty(value = "ShopName")
    private String shopName;

    //商户LOGO
    @ApiModelProperty(value = "ShopLogo")
    private String shopLogo;

    //一级业态ID
    private Integer commercialTypeId;

    // 一级业态名称
    private String commercialTypeName;

    //二级业态ID
    private Integer subCommercialTypeId;

    // 二级业态名称
    public String subCommercialTypeName;

    //商户 拼音 名称
    @ApiModelProperty(value = "PinYin")
    private String pinYin;

    //拼音首字母
    @ApiModelProperty(value = "Initial")
    private String initial;

    //endregion

    private List<Floor> floors;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public String getInitial() {
        return initial;
    }

    public void setInitial(String initial) {
        this.initial = initial;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public List<Floor> getFloors() {
        return floors;
    }

    public void setFloors(List<Floor> floors) {
        this.floors = floors;
    }

    public static class Floor {
        public Integer floorID;

        public String floorName;

        public String doorNo;

        public Integer getFloorID() {
            return floorID;
        }

        public void setFloorID(Integer floorID) {
            this.floorID = floorID;
        }

        public String getFloorName() {
            return floorName;
        }

        public void setFloorName(String floorName) {
            this.floorName = floorName;
        }

        public String getDoorNo() {
            return doorNo;
        }

        public void setDoorNo(String doorNo) {
            this.doorNo = doorNo;
        }
    }

}
