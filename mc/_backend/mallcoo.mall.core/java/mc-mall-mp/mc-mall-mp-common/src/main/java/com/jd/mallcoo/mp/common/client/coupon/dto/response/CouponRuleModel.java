package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 优惠券规则模型
 * 对应 C#: CouponRuleModel
 */
@Data
@Accessors(chain = true)
public class CouponRuleModel {
    
    /** 规则ID */
    private Long ruleID;
    
    /** 规则名称 */
    private String ruleName;
    
    /** 商场ID */
    private Long mallID;
    
    /** 优惠券类型 */
    private Integer couponType;
    
    /** 优惠券面额 */
    private Double couponValue;
    
    /** 使用门槛 */
    private Double useThreshold;
    
    /** 有效期类型 */
    private Integer validityType;
    
    /** 有效期天数 */
    private Integer validityDays;
    
    /** 状态 */
    private Integer status;
    
    /** 创建时间 */
    private String createTime;
}