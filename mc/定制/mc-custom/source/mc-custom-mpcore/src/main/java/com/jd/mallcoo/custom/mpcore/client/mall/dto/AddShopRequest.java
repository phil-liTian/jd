package com.jd.mallcoo.custom.mpcore.client.mall.dto;

import java.util.List;

public class AddShopRequest {
    private long mallId;
    private String name;
    private String shopCode;
    /**
     * 补充名称(门店名称)(别名)
     */
    private String secondaryName;
    private String area;
    private String searchNum;
    private String pinYin;
    private int commercialTypeId;
    private int commercialTypeID;
    private String commercialTypeName;
    private int subCommercialTypeId;
    private int subCommercialTypeID;
    private String subCommercialTypeName;
    private Integer shopType;
    private Integer shopMode;
    private String desc;
    private String address;
    private List<TelPhone> telphoneList;
    private List<TelPhone> telPhoneList;
    private String logo;
    private String photo;
    private List<ShopFloor> shopFloorList;
    private String businessHours;
    private long blockId;
    private String blockName;
    private String mainId;
    private Integer status;
    private long updatorId;
    private String updator;
    private Boolean shelOff;
    /**
     * 卡优惠
     */
    private String promotionInfo;

    public Boolean getShelOff() {
        return shelOff;
    }

    public void setShelOff(Boolean shelOff) {
        this.shelOff = shelOff;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public String getArea() {
        return area;
    }

    public void setArea(String area) {
        this.area = area;
    }

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public int getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(int commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public int getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(int subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public int getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(int commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public int getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(int subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Integer getShopMode() {
        return shopMode;
    }

    public void setShopMode(Integer shopMode) {
        this.shopMode = shopMode;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public List<TelPhone> getTelphoneList() {
        return telphoneList;
    }

    public void setTelphoneList(List<TelPhone> telphoneList) {
        this.telphoneList = telphoneList;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public List<ShopFloor> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloor> shopFloorList) {
        this.shopFloorList = shopFloorList;
    }

    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public long getBlockId() {
        return blockId;
    }

    public void setBlockId(long blockId) {
        this.blockId = blockId;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public String getMainId() {
        return mainId;
    }

    public void setMainId(String mainId) {
        this.mainId = mainId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public List<TelPhone> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getPromotionInfo() {
        return promotionInfo;
    }

    public void setPromotionInfo(String promotionInfo) {
        this.promotionInfo = promotionInfo;
    }

    public static class TelPhone
    {
        //
        // 摘要:
        //     号码说明
        private String phoneRemark;
        //
        // 摘要:
        //     固定电话号码
        private String phone;

        public String getPhoneRemark() {
            return phoneRemark;
        }

        public void setPhoneRemark(String phoneRemark) {
            this.phoneRemark = phoneRemark;
        }

        public String getPhone() {
            return phone;
        }

        public void setPhone(String phone) {
            this.phone = phone;
        }
    }
    public static class ShopFloor{

        //
        // 摘要:
        //     楼层系统id
        private int floorId;
        //
        // 摘要:
        //     所在楼层
        private String florName;
        private String floorName;
        //
        // 摘要:
        //     铺位号
        private String doorNo;
        //
        // 摘要:
        //     室内定位坐标X
        private double innerLocationX;
        //
        // 摘要:
        //     室内定位坐标Y
        private double innerLocationY;
        //
        // 摘要:
        //     平面图中区域ID
        private String mapAreaId;
        //
        // 摘要:
        //     是否删除
        private boolean delLoc;

        public int getFloorId() {
            return floorId;
        }

        public void setFloorId(int floorId) {
            this.floorId = floorId;
        }

        public String getFlorName() {
            return florName;
        }

        public void setFlorName(String florName) {
            this.florName = florName;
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

        public double getInnerLocationX() {
            return innerLocationX;
        }

        public void setInnerLocationX(double innerLocationX) {
            this.innerLocationX = innerLocationX;
        }

        public double getInnerLocationY() {
            return innerLocationY;
        }

        public void setInnerLocationY(double innerLocationY) {
            this.innerLocationY = innerLocationY;
        }

        public String getMapAreaId() {
            return mapAreaId;
        }

        public void setMapAreaId(String mapAreaId) {
            this.mapAreaId = mapAreaId;
        }

        public boolean isDelLoc() {
            return delLoc;
        }

        public void setDelLoc(boolean delLoc) {
            this.delLoc = delLoc;
        }
    }

}
