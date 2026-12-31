package com.jd.mallcoo.custom.mpcore.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.apache.kafka.common.protocol.types.Field;

import java.util.List;

public class PutInCouponsParam {

    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 用户Id
     */
    @JsonProperty("UserID")
    private long userId;

    /**
     * 操作人姓名【必填】
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 商户ID【商户业务必填，其它业务请勿传入】
     */
    @JsonProperty("ShopID")
    private long shopID;

    //
    // 摘要:
    //     新增的卡券投放【新增必填】
    @JsonProperty("AddPutInCoupon")
    private List<PutInCouponEntity> addPutInCoupon;
    //
    // 摘要:
    //     修改的卡券投放信息【修改必填】
    @JsonProperty("UpdatePutInCoupon")
    private List<PutInCouponEntity> updatePutInCoupon;
    //
    // 摘要:
    //     删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】
    @JsonProperty("DeletePutInCoupon")
    private List<PutInCouponEntity> deletePutInCoupon;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public List<PutInCouponEntity> getAddPutInCoupon() {
        return addPutInCoupon;
    }

    public void setAddPutInCoupon(List<PutInCouponEntity> addPutInCoupon) {
        this.addPutInCoupon = addPutInCoupon;
    }

    public List<PutInCouponEntity> getUpdatePutInCoupon() {
        return updatePutInCoupon;
    }

    public void setUpdatePutInCoupon(List<PutInCouponEntity> updatePutInCoupon) {
        this.updatePutInCoupon = updatePutInCoupon;
    }

    public List<PutInCouponEntity> getDeletePutInCoupon() {
        return deletePutInCoupon;
    }

    public void setDeletePutInCoupon(List<PutInCouponEntity> deletePutInCoupon) {
        this.deletePutInCoupon = deletePutInCoupon;
    }
}
