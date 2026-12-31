package com.jd.mallcoo.tuan.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

@Schema(description = "团对应券商场Or商户集合DTO")
public class TuanCoupon {

    @Schema(description = "券规则ID")
    @JsonProperty("CouponRuleID")
    private long couponRuleId;

    @Schema(description = "是否商场券")
    @JsonProperty("IsMallCoupon")
    private boolean isMallCoupon;

    @Schema(description = "券对应商户集合")
    @JsonProperty("ShopIDList")
    private List<Long> shopIdList;

    public long getCouponRuleId() {
        return couponRuleId;
    }

    public void setCouponRuleId(long couponRuleId) {
        this.couponRuleId = couponRuleId;
    }

    public boolean getIsMallCoupon() {
        return isMallCoupon;
    }

    public void setIsMallCoupon(boolean isMallCoupon) {
        this.isMallCoupon = isMallCoupon;
    }

    public List<Long> getShopIdList() {
        return shopIdList;
    }

    public void setShopIdList(List<Long> shopIdList) {
        this.shopIdList = shopIdList;
    }
}