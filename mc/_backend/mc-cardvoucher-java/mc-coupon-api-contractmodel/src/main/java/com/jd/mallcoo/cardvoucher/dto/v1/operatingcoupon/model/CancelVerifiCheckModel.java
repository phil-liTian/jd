package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifiCheck;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 撤销核销 出参
 */
@Data
public class CancelVerifiCheckModel implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 检查的卡券的返回结果集
     */
    private List<CouponInfoCancelVerifiCheck> couponInfoList;
}
