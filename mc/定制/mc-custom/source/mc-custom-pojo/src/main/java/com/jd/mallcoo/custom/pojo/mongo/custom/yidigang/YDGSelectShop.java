package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 精选商户
 */
@Document(collection = "YDGSelectShop")
public class YDGSelectShop extends BaseMallIdEntity {

    //店铺背景图
    @Field(value = "BgImage")
    private String bgImage;

    //精选商户标签
    @Field(value = "SelectedShopTag")
    private boolean selectedShopTag;

    //新店标签
    @Field(value = "NewShopTag")
    private boolean newShopTag;

    //新店推荐标签
    @Field(value = "RecommendedShopTag")
    private boolean recommendedShopTag;

    //region 商户信息
    // 商户ID
    @Field(value = "ShopID")
    private Long shopID;

    //商户名称
    @Field(value = "ShopName")
    private String shopName;

    //商户LOGO
    @Field(value = "ShopLogo")
    private String shopLogo;

    //一级业态ID
    @Field(value = "CommercialTypeId")
    private Integer commercialTypeId;

    // 一级业态名称
    @Field(value = "CommercialTypeName")
    private String commercialTypeName;

    //二级业态ID
    @Field(value = "SubCommercialTypeId")
    private Integer subCommercialTypeId;

    // 二级业态名称
    @Field(value = "SubCommercialTypeName")
    private String subCommercialTypeName;

    //商户 拼音 名称
    @Field(value = "PinYin")
    private String pinYin;

    //拼音首字母
    @Field(value = "Initial")
    private String initial;

    @Field(value = "Floors")
    private List<Floor> floors;

    //endregion

    //权重
    @Field(value = "Rank")
    private  int rank;
    /**
     * 0:禁用; 1:启用;
     */
    @Field(value = "Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getBgImage() {
        return bgImage;
    }

    public void setBgImage(String bgImage) {
        this.bgImage = bgImage;
    }

    public boolean isSelectedShopTag() {
        return selectedShopTag;
    }

    public void setSelectedShopTag(boolean selectedShopTag) {
        this.selectedShopTag = selectedShopTag;
    }

    public boolean isNewShopTag() {
        return newShopTag;
    }

    public void setNewShopTag(boolean newShopTag) {
        this.newShopTag = newShopTag;
    }

    public boolean isRecommendedShopTag() {
        return recommendedShopTag;
    }

    public void setRecommendedShopTag(boolean recommendedShopTag) {
        this.recommendedShopTag = recommendedShopTag;
    }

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


    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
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

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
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

    public List<Floor> getFloors() {
        return floors;
    }

    public void setFloors(List<Floor> floors) {
        this.floors = floors;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public static class Floor {
        @Field(value = "FloorID")
        private Integer floorID;

        @Field(value = "FloorName")
        private String floorName;

        @Field(value = "DoorNo")
        private String doorNo;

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
