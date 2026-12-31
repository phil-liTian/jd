package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.jd.mallcoo.custom.contract.base.ShopInfoV3Dto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetShoppingCardDetailModel extends GetShoppingCardModel{


    /**
     * 卡购买有效期（活动时间）
     */
    @ApiModelProperty(value = "卡购买有效期")
    private LocalDateTime startTime;
    /**
     * 卡购买有效期
     */
    @ApiModelProperty(value = "卡购买有效期")
    private LocalDateTime endTime;

    /**
     * 总库存(张）
     */
    @ApiModelProperty(value = "总库存")
    private Integer storeCount;

    /**
     * 售出数量
     */
    @ApiModelProperty(value = "售出数量")
    private Integer salesCount;

    /**
     * 每人限购 0;不限制
     */
    @ApiModelProperty(value = "每人限购")
    private Integer limitCount;

    /**
     * 卡样详情图片地址
     */
    @ApiModelProperty(value = "卡样详情图片地址")
    private String cardDetailImage;

    /**
     * 提货卡使用规则
     */
    @ApiModelProperty(value = "提货卡使用规则")
    private String usageRules;


    @ApiModelProperty(value = "Rank")
    private Integer rank;


    /**
     * 适用商户
     */
    @ApiModelProperty(value = "ShopInfoList")
    private List<ShopInfoV3Dto> shopInfoList;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getSalesCount() {
        return salesCount;
    }

    public void setSalesCount(Integer salesCount) {
        this.salesCount = salesCount;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    public String getCardDetailImage() {
        return cardDetailImage;
    }

    public void setCardDetailImage(String cardDetailImage) {
        this.cardDetailImage = cardDetailImage;
    }

    public String getUsageRules() {
        return usageRules;
    }

    public void setUsageRules(String usageRules) {
        this.usageRules = usageRules;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }
}
