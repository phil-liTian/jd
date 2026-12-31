package com.jd.mallcoo.custom.contract.request.xtd.shop;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取推荐商户列表请求
 * 按二级业态优先、一级业态次之、全量兜底的逻辑，按 Rank 权重降序返回指定数量的商户
 */
public class GetShopRecommendRequest extends BaseMallIDRequest {

    /**
     * 一级业态ID
     */
    @ApiModelProperty(value = "一级业态ID")
    private Integer commercialTypeID;

    /**
     * 二级业态ID
     */
    @ApiModelProperty(value = "二级业态ID")
    private Integer subCommercialTypeID;

    /**
     * 需要返回的商户数量
     */
    @ApiModelProperty(value = "需要返回的商户数量", required = true)
    private Integer count;

    /**
     * 需要排除的商户ID（当前商户ID，查询结果不包含该商户）
     */
    @ApiModelProperty(value = "需要排除的商户ID（查询结果不包含该商户）")
    private Long shopId;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public Integer getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(Integer subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}