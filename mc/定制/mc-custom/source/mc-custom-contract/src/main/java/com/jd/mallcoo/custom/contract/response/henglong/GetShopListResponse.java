package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetShopListResponse {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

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
    //
    // 摘要:
    //     铺位号
    @ApiModelProperty(value = "铺位号")
    private String doorNo;

    /**
     * 图例 / 存入图例ID
     */
    @ApiModelProperty(value = "图例")
    private List<Integer> legendList;

    /**
     * 图例 / 存入图例ID
     */
    @ApiModelProperty(value = "图例信息")
    private List<ShopLegendModel> legendInfoList;

    //
    // 摘要:
    //     业态名称 一级
    @ApiModelProperty(value = "业态名称 一级")
    private String commercialTypeName;

    //
    // 摘要:
    //     业态名称 二级
    @ApiModelProperty(value = "业态名称 二级")
    private String subCommercialTypeName;

    public List<ShopLegendModel> getLegendInfoList() {
        return legendInfoList;
    }

    public void setLegendInfoList(List<ShopLegendModel> legendInfoList) {
        this.legendInfoList = legendInfoList;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public List<Integer> getLegendList() {
        return legendList;
    }

    public void setLegendList(List<Integer> legendList) {
        this.legendList = legendList;
    }
}
