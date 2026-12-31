package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 线下积分作废回调参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CRMBonusInvalidCallBackParam {

    /**
     * 引用ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 积分动作
     */
    @JsonProperty("BonusAction")
    private Integer bonusAction;

    /**
     * 描述
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 卡引用ID
     */
    @JsonProperty("CardRefID")
    private String cardRefID;
}
