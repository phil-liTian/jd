package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 会员卡号回滚积分参数
 */
@Data
public class RevokeBonusByCardNoParam {
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 原始事务ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 退款事务ID
     */
    @JsonProperty("ReturnTransID")
    private String returnTransID;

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

    /**
     * 其他信息
     */
    @JsonProperty("Other")
    private String other;
}
