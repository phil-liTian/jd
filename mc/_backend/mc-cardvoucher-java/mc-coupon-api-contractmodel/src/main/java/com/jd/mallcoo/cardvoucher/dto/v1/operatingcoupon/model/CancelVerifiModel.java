package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifi;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 券撤销核销 出参
 */
@Data
public class CancelVerifiModel implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 撤销券操作结果集合
     */
    private List<CouponInfoCancelVerifi> couponInfoList;
}
