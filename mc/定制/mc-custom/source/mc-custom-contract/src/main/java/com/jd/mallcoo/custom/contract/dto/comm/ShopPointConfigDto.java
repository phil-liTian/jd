package com.jd.mallcoo.custom.contract.dto.comm;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */
public class ShopPointConfigDto {
    /**
     * 商户id
     */
    @JsonProperty("ShopId")
    private long shopId;
    /**
     * 积分类型
     */
    @JsonProperty("PointType")
    private String pointType;
    /**
     * 积分规则ID
     */
    @JsonProperty("PointContentId")
    private Long pointContentId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getPointType() {
        return pointType;
    }

    public void setPointType(String pointType) {
        this.pointType = pointType;
    }

    public Long getPointContentId() {
        return pointContentId;
    }

    public void setPointContentId(Long pointContentId) {
        this.pointContentId = pointContentId;
    }
}
