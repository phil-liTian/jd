package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 待审核奖励模型
 * 对应 C#: WaitApproveBonusModel
 */
@Data
@Accessors(chain = true)
public class WaitApproveBonusModel {
    
    /** 记录ID */
    private Long id;
    
    /** 商场ID */
    private Long mallID;
    
    /** 用户ID */
    private Long userID;
    
    /** 奖励金额 */
    private BigDecimal bonusAmount;
    
    /** 状态 */
    private Integer status;
    
    /** 创建时间 */
    private LocalDateTime createTime;
    
    /** 用户昵称 */
    private String nickName;
    
    /** 用户头像 */
    private String avatarUrl;
}
