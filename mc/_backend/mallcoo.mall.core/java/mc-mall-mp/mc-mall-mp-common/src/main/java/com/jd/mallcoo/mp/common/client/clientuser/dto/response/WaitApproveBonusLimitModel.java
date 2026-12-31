package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;

/**
 * 待审核奖励限额模型
 * 对应 C#: WaitApproveBonusLimitModel
 */
@Data
@Accessors(chain = true)
public class WaitApproveBonusLimitModel {
    
    /** 商场ID */
    private Long mallID;
    
    /** 限额 */
    private BigDecimal limitAmount;
    
    /** 已用金额 */
    private BigDecimal usedAmount;
    
    /** 剩余金额 */
    private BigDecimal remainAmount;
}
