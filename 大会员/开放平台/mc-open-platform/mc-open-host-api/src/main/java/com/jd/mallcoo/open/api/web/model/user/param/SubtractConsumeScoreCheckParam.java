package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 扣减积分检查参数
 */
@Data
public class SubtractConsumeScoreCheckParam {
    /**
     * 事务ID
     */
    @JsonProperty("TransID")
    private String transID;
}
