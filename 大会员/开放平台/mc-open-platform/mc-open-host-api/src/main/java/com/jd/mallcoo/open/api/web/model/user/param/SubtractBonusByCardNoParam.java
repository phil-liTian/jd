package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 会员卡号扣减积分参数
 */
@Data
public class SubtractBonusByCardNoParam {
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 事务ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 积分数量
     */
    @JsonProperty("Score")
    private Double score;

    /**
     * 积分事件类型
     */
    @JsonProperty("ScoreEvent")
    private Integer scoreEvent;

    /**
     * 原因
     */
    @JsonProperty("Reason")
    private String reason;
}
