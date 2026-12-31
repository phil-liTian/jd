package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;

/**
 * 扣减积分记录模型
 */
@Data
public class GetDeductScoreRecordModel {
    /**
     * 事务ID
     */
    private String transID;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String mallCardNo;

    /**
     * 交易时间
     */
    private Date tradeTime;

    /**
     * 扣减积分
     */
    private Integer score;
}
