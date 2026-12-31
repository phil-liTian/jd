package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * 电商商户
 */
public class SelectShopDto extends BaseDto {

    //店铺背景图
    @ApiModelProperty(value = "店铺背景图")
    @ExcelProperty(index = 5,value = "店铺背景图")
    private String bgImage;

    //精选商户标签
    @ApiModelProperty(value = "精选商户标签")
    @ExcelProperty(index = 6,value = "精选商户标签")
    private boolean selectedShopTag;

    //新店标签
    @ApiModelProperty(value = "新店标签")
    @ExcelProperty(index = 7,value = "新店标签")
    private boolean newShopTag;

    //新店推荐标签
    @ApiModelProperty(value = "新店推荐标签")
    @ExcelProperty(index = 8,value = "新店推荐标签")
    private boolean recommendedShopTag;

    //region 商户信息
    // 商户ID
    @ExcelProperty(index = 0,value = "商户ID")
    private Long shopID;

    //商户名称
    @ExcelProperty(index = 1,value = "商户名称")
    private String shopName;

    //商户LOGO
    @ExcelProperty(index = 2,value = "商户LOGO")
    private String shopLogo;

    //一级业态ID
    @ExcelIgnore
    private Integer commercialTypeId;

    // 一级业态名称
    @ExcelProperty(index = 3,value = "一级业态名称")
    private String commercialTypeName;

    //二级业态ID
    @ExcelIgnore
    private Integer subCommercialTypeId;

    // 二级业态名称
    @ExcelProperty(index = 4,value = "二级业态名称")
    public String subCommercialTypeName;

    //商户 拼音 名称
    @ExcelIgnore
    private String pinYin;

    //拼音首字母
    @ExcelIgnore
    private String initial;

    //endregion

    //权重
    @ApiModelProperty(value = "权重")
    @ExcelProperty(index = 9,value = "权重")
    private int rank;

    /**
     * 0:禁用; 1:启用;
     */
    @ApiModelProperty(value = "状态")
    @ExcelIgnore
    private Integer status;
    @ExcelProperty(index = 10,value = "状态")
    private String statusStr;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        String statusStr = "";
        if(status != null){
            switch (status){
                case 0:
                    statusStr = "禁用";
                    break;
                case 1:
                    statusStr = "启用";
                    break;
                default:
                    statusStr ="";
                    break;
            }
        }
        this.statusStr = statusStr;
        this.status = status;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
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
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }
}
