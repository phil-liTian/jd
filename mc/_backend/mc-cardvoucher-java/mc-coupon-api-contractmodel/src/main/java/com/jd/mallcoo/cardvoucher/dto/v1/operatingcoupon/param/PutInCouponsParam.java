package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 初始投放，或者投放修改模型
 */
@Data
public class PutInCouponsParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 操作人ID
     */
    private Long userID;

    /**
     * 操作人姓名
     */
    private String userName;

    /**
     * 新增的卡券投放
     */
    private List<PutInCouponEntity> addPutInCoupon;

    /**
     * 修改的卡券投放信息
     */
    private List<PutInCouponEntity> updatePutInCoupon;

    /**
     * 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除
     */
    private List<PutInCouponEntity> deletePutInCoupon;

    public PutInCouponsParam() {
        this.addPutInCoupon = new ArrayList<>();
        this.updatePutInCoupon = new ArrayList<>();
        this.deletePutInCoupon = new ArrayList<>();
    }
}
