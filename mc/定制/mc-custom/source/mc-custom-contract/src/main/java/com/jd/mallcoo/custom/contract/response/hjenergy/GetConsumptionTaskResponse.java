package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetConsumptionTaskResponse {

    @ApiModelProperty(value = "任务列表提示文案")
    private String listPromptText;

    @ApiModelProperty(value = "任务ID")
    private long id;

    @ApiModelProperty(value = "商户列表")
    private List<ConsumptionShopInfoDto> shopInfoDtoList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getListPromptText() {
        return listPromptText;
    }

    public void setListPromptText(String listPromptText) {
        this.listPromptText = listPromptText;
    }

    public List<ConsumptionShopInfoDto> getShopInfoDtoList() {
        return shopInfoDtoList;
    }

    public void setShopInfoDtoList(List<ConsumptionShopInfoDto> shopInfoDtoList) {
        this.shopInfoDtoList = shopInfoDtoList;
    }

    public static class ConsumptionShopInfoDto {

        @ApiModelProperty(value = "商户ID")
        private long shopID;

        @ApiModelProperty(value = "商户名")
        private String name;

        @ApiModelProperty(value = "楼层系统id")
        private int floorID;

        @ApiModelProperty(value = "所在楼层")
        private String floorName;

        @ApiModelProperty(value = "商户Logo")
        private String logo;

        @ApiModelProperty(value = "一级业态ID")
        private int commercialTypeID;

        @ApiModelProperty(value = "一级业态名称")
        private String commercialTypeName;

        @ApiModelProperty(value = "铺位号")
        private String doorNo;

        @ApiModelProperty(value = "是否积分商户")
        private boolean hasPointShop;

        public boolean isHasPointShop() {
            return hasPointShop;
        }

        public void setHasPointShop(boolean hasPointShop) {
            this.hasPointShop = hasPointShop;
        }

        public long getShopID() {
            return shopID;
        }

        public void setShopID(long shopID) {
            this.shopID = shopID;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public int getFloorID() {
            return floorID;
        }

        public void setFloorID(int floorID) {
            this.floorID = floorID;
        }

        public String getFloorName() {
            return floorName;
        }

        public void setFloorName(String floorName) {
            this.floorName = floorName;
        }

        public String getLogo() {
            return logo;
        }

        public void setLogo(String logo) {
            this.logo = logo;
        }

        public int getCommercialTypeID() {
            return commercialTypeID;
        }

        public void setCommercialTypeID(int commercialTypeID) {
            this.commercialTypeID = commercialTypeID;
        }

        public String getCommercialTypeName() {
            return commercialTypeName;
        }

        public void setCommercialTypeName(String commercialTypeName) {
            this.commercialTypeName = commercialTypeName;
        }

        public String getDoorNo() {
            return doorNo;
        }

        public void setDoorNo(String doorNo) {
            this.doorNo = doorNo;
        }
    }
}
