package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 优惠券投放管理模型
 * 对应 C#: PutInCouponManageModel
 */
@Data
@Accessors(chain = true)
public class PutInCouponManageModel {
    
    /** 投放ID */
    private Long putInID;
    
    /** 规则ID */
    private Long ruleID;
    
    /** 规则名称 */
    private String ruleName;
    
    /** 商场ID */
    private Long mallID;
    
    /** 投放数量 */
    private Integer putInCount;
    
    /** 已领取数量 */
    private Integer receivedCount;
    
    /** 开始时间 */
    private String startTime;
    
    /** 结束时间 */
    private String endTime;
    
    /** 状态 */
    private Integer status;
}