package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import java.util.List;

/**
 * 电商商户
 */
public class GetShopInfoDto {

    //region 商户信息
    // 商户ID
    public Long ShopID;

    //商户名称
    public String ShopName;

    //商户LOGO
    public String ShopLogo;

    // 楼层
    public List<Floor> Floors;

    //一级业态ID
    public Integer CommercialTypeId;

    // 一级业态名称
    public String CommercialTypeName;

    //二级业态ID
    public Integer SubCommercialTypeId;

    // 二级业态名称
    public String SubCommercialTypeName;

    //商户 拼音 名称
    public String PinYin;

    //拼音首字母
    public String Initial;

    //endregion


    public Long getShopID() {
        return ShopID;
    }

    public void setShopID(Long shopID) {
        ShopID = shopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String shopName) {
        ShopName = shopName;
    }

    public String getShopLogo() {
        return ShopLogo;
    }

    public void setShopLogo(String shopLogo) {
        ShopLogo = shopLogo;
    }

    public List<Floor> getFloors() {
        return Floors;
    }

    public void setFloors(List<Floor> floors) {
        Floors = floors;
    }


    public String getCommercialTypeName() {
        return CommercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        CommercialTypeName = commercialTypeName;
    }


    public String getSubCommercialTypeName() {
        return SubCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        SubCommercialTypeName = subCommercialTypeName;
    }

    public String getPinYin() {
        return PinYin;
    }

    public void setPinYin(String pinYin) {
        PinYin = pinYin;
    }

    public String getInitial() {
        return Initial;
    }

    public void setInitial(String initial) {
        Initial = initial;
    }

    public Integer getCommercialTypeId() {
        return CommercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        CommercialTypeId = commercialTypeId;
    }

    public Integer getSubCommercialTypeId() {
        return SubCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        SubCommercialTypeId = subCommercialTypeId;
    }

    public static class Floor {

        public Integer FloorID;

        public String FloorName;

        public String DoorNo;

        public Integer getFloorID() {
            return FloorID;
        }

        public void setFloorID(Integer floorID) {
            FloorID = floorID;
        }

        public String getFloorName() {
            return FloorName;
        }

        public void setFloorName(String floorName) {
            FloorName = floorName;
        }

        public String getDoorNo() {
            return DoorNo;
        }

        public void setDoorNo(String doorNo) {
            DoorNo = doorNo;
        }
    }
}
