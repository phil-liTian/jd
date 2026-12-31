package com.jd.mallcoo.cardvoucher.dto.v1.putin.param;

import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;

/**
 * 初始投放，或者投放修改模型
 */
public class PutInCouponsParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 操作人ID
     */
    private long UserID;

    /**
     * 操作人姓名
     */
    private String UserName;

    /**
     * 新增的卡券投放
     */
    private List<PutInCouponEntity> AddPutInCoupon;

    /**
     * 修改的卡券投放信息
     */
    private List<PutInCouponEntity> UpdatePutInCoupon;

    /**
     * 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除
     */
    private List<PutInCouponEntity> DeletePutInCoupon;

    /**
     * 默认构造函数
     */
    public PutInCouponsParam() {
        AddPutInCoupon = new ArrayList<>();
        UpdatePutInCoupon = new ArrayList<>();
        DeletePutInCoupon = new ArrayList<>();
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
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