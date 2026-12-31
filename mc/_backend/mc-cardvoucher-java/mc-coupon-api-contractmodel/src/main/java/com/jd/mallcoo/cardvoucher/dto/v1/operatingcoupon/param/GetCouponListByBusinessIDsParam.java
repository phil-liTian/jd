package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据事务ID集合获取对应的卡券集合 入参
 */
@Data
public class GetCouponListByBusinessIDsParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    private Long uid;

    /**
     * 需要查询的事务ID集合【必填】
     */
    private List<String> businessIDList;
}
