package com.jd.mallcoo.open.api.web.model.coupon.v2.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 批量核销卡券
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BatchUseByVCodesOut {

    /**
     * 券模板编号
     */
    private String couponRuleNo;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 核销时间
     */
    private Date operatorTime;

    /**
     * 核销结果代码
     */
    private Integer code;

    /**
     * 核销结果描述
     */
    private String codeMsg;
}
