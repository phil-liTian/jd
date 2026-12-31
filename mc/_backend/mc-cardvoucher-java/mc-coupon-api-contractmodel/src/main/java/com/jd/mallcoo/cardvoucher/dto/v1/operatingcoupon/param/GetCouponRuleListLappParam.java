package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】 入参
 */
@Data
public class GetCouponRuleListLappParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 用户ID【选填】
     */
    private Long userID;

    /**
     * 券投放ID集合【必填】
     */
    private List<Long> picmidList;
}
