package com.jd.mallcoo.open.api.web.model.score.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.LocalDateTime;

/**
 * 获取用户即将清零积分返回信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserExpiredBounsModel {

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 即将过期积分
     */
    private Integer expiredBonus;

    /**
     * 过期时间
     */
    private LocalDateTime expireTime;
}
