package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取券模板集合输入项
 */
@Data
public class GetCouponRuleListIn implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 券模板ID
     */
    private Long cardVoucherRuleID;

    /**
     * 投放ID
     */
    private Long putInCouponID;
}
