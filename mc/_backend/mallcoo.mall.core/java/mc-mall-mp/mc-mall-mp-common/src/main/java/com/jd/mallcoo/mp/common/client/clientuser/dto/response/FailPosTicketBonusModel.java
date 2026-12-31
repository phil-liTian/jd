package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 失败的POS票奖励模型
 * 对应 C#: FailPosTicketBonusModel
 */
@Data
@Accessors(chain = true)
public class FailPosTicketBonusModel {
    
    /** 记录ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 用户ID */
    private Long userID;
    
    /** 订单号 */
    private String orderNo;
    
    /** 奖励金额 */
    private BigDecimal bonusAmount;
    
    /** 失败原因 */
    private String failReason;
    
    /** 创建时间 */
    private LocalDateTime createTime;
    
    /** 用户昵称 */
    private String nickName;
}
