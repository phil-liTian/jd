package com.jd.mallcoo.open.api.web.model.lottery;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 扣减用户抽奖机会参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ReduceUserChanceParam {

    /**
     * 抽奖ID
     */
    @JsonProperty("BiID")
    private Long biID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 需扣减的机会数量
     */
    @JsonProperty("Count")
    private Integer count;
}
