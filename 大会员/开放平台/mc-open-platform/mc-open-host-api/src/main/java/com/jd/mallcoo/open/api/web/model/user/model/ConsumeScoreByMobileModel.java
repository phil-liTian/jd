package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;

/**
 * 消费增加积分返回模型（手机号）
 */
@Data
public class ConsumeScoreByMobileModel {
    /**
     * 获得积分
     */
    private Double score;

    /**
     * 当前积分
     */
    private Double curScore;

    /**
     * 操作时间
     */
    private Date operateTime;
}
