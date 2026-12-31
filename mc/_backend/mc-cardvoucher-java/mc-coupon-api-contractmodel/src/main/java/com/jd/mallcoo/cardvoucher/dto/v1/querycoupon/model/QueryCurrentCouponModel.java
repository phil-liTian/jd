package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.QueryCurrentCouponEntity;

/**
 * 查询当前用户当前时间点可以使用的优惠券列表
 */
public class QueryCurrentCouponModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券列表
     */
    private List<QueryCurrentCouponEntity> CouponList;

    /**
     * 构造函数
     */
    public QueryCurrentCouponModel() {
        CouponList = new ArrayList<>();
    }

    public List<QueryCurrentCouponEntity> getCouponList() {
        return CouponList;
    }

    public void setCouponList(List<QueryCurrentCouponEntity> couponList) {
        CouponList = couponList;
    }
}