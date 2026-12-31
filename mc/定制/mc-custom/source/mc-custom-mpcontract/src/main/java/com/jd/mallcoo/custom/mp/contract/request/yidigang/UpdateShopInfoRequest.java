package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

public class UpdateShopInfoRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "id")
    private int id;

    //店铺背景图
    private String bgImage;

    //精选商户标签
    private boolean selectedShopTag;

    //新店标签
    private boolean newShopTag;

    //新店推荐标签
    private boolean recommendedShopTag;

    //region 商户信息
    // 商户ID
    private Long shopID;

    //商户名称
    private String shopName;

    //商户LOGO
    private String shopLogo;

    //一级业态ID
    private Integer commercialTypeId;

    // 一级业态名称
    private String commercialTypeName;

    //二级业态ID
    private Integer subCommercialTypeId;

    // 二级业态名称
    public String SubCommercialTypeName;

    private List<Floor> floors;

    //商户 拼音 名称
    private String pinYin;

    //拼音首字母
    private String initial;
    //endregion

    //权重
    private  int rank;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public List<Floor> getFloors() {
        return floors;
    }

    public void setFloors(List<Floor> floors) {
        this.floors = floors;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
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
        return SubCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        SubCommercialTypeName = subCommercialTypeName;
    }


    public static class Floor {

        private Integer floorID;

        private String floorName;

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
