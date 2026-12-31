package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取券模板集合 入参
 */
@Data
public class GetCouponRuleListParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    private List<GetCouponRuleListIn> getCouponRuleInList;
}
