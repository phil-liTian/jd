package com.jd.mallcoo.service.contract.dto.v1.putin.param;

import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInCouponEntity;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 初始投放，或者投放修改模型
 */
@ApiModel("初始投放，或者投放修改模型")
public class PutInCouponsParam {

    @ApiModelProperty(value = "集团ID【集团业务必填，否则请勿传入】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场业务必填，集团业务请勿传入】", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户ID【商户业务必填，其它业务请勿传入】", required = false)
    private long ShopID;

    @ApiModelProperty(value = "操作人ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "操作人姓名【必填】", required = true)
    private String UserName;

    @ApiModelProperty(value = "新增的卡券投放【新增必填】", required = true)
    private List<PutInCouponEntity> AddPutInCoupon;

    @ApiModelProperty(value = "修改的卡券投放信息【修改必填】", required = true)
    private List<PutInCouponEntity> UpdatePutInCoupon;

    @ApiModelProperty(value = "删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】", required = true)
    private List<PutInCouponEntity> DeletePutInCoupon;

    public PutInCouponsParam() {
        AddPutInCoupon = new ArrayList<>();
        UpdatePutInCoupon = new ArrayList<>();
        DeletePutInCoupon = new ArrayList<>();
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long groupID) {
        GroupID = groupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public List<PutInCouponEntity> getAddPutInCoupon() {
        return AddPutInCoupon;
    }

    public void setAddPutInCoupon(List<PutInCouponEntity> addPutInCoupon) {
        AddPutInCoupon = addPutInCoupon;
    }

    public List<PutInCouponEntity> getUpdatePutInCoupon() {
        return UpdatePutInCoupon;
    }

    public void setUpdatePutInCoupon(List<PutInCouponEntity> updatePutInCoupon) {
        UpdatePutInCoupon = updatePutInCoupon;
    }

    public List<PutInCouponEntity> getDeletePutInCoupon() {
        return DeletePutInCoupon;
    }

    public void setDeletePutInCoupon(List<PutInCouponEntity> deletePutInCoupon) {
        DeletePutInCoupon = deletePutInCoupon;
    }
}
