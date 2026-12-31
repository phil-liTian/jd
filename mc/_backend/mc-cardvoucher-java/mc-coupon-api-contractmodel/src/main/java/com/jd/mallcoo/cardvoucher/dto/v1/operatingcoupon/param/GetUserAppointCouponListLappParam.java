package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取某商场下用户指定的券 入参
 */
@Data
public class GetUserAppointCouponListLappParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 券ID集合
     */
    private List<Long> cviiDList;
}
