package com.jd.mallcoo.open.contract.proxy.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.PutInCouponEntity;

import java.util.ArrayList;
import java.util.List;

public class PutInCouponsRequest {

    /**
     * 集团ID【集团业务必填，否则请勿传入】
     */
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 商场ID【商场业务必填，集团业务请勿传入】
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID【商户业务必填，其它业务请勿传入】
     */
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 操作人ID【必填】
     */
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 操作人姓名【必填】
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 新增的卡券投放【新增必填】
     */
    @JsonProperty("AddPutInCoupon")
    private List<PutInCouponEntity> addPutInCoupon = new ArrayList<>();

    /**
     * 修改的卡券投放信息【修改必填】
     */
    @JsonProperty("UpdatePutInCoupon")
    private List<PutInCouponEntity> updatePutInCoupon = new ArrayList<>();

    /**
     * 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】
     */
    @JsonProperty("DeletePutInCoupon")
    private List<PutInCouponEntity> deletePutInCoupon = new ArrayList<>();

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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
