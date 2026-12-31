package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

public class GetShopListResponse {

    public GetShopListResponse(){

    }
    public GetShopListResponse(Long sID, String sName, String logoStr){
        shopID = sID;
        shopName = sName;
        logo = logoStr;
    }
    public GetShopListResponse(Long sID, String sName, String logoStr, Integer fId, String fName, String dNo){
        shopID = sID;
        shopName = sName;
        logo = logoStr;
        floorID = fId;
        floorName = fName;
        doorNo = dNo;
    }
    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    //
    // 摘要:
    //     Logo
    @ApiModelProperty(value = "Logo")
    private String logo;

    //
    // 摘要:
    //     楼层系统id
    @ApiModelProperty(value = "楼层系统id")
    private Integer floorID;
    //
    // 摘要:
    //     所在楼层
    @ApiModelProperty(value = "所在楼层")
    private String floorName;

    @ApiModelProperty(value = "门牌号")
    private String doorNo;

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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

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
