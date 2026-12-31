package com.jd.mallcoo.open.api.web.model.user.v2.model;

import lombok.Data;
import java.util.Date;

/**
 * 消费增加积分
 *
 * @author converted from C#
 */
@Data
public class ConsumeScoreByCardNoModel {
    /**
     * 本次积分
     */
    private Double score;

    /**
     * 当前总积分
     */
    private Double curScore;

    /**
     * 操作时间
     */
    private Date operateTime;
}
