package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 根据用户ID扣除会员积分参数
 */
@Data
public class SubtractByOpenUserIDParam {
    /**
     * 开放平台用户ID
     */
    @JsonProperty("OpenUserId")
    private String openUserId;

    /**
     * 用户Token（可选）
     */
    @JsonProperty("UserToken")
    private String userToken;

    /**
     * 事务ID（当前应用下不得重复，保证提交的唯一性）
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
