package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 积分变更通知参数 V1
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ScoreChangeInformParam {

    /**
     * 交易ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 第三方卡ID
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 交易金额
     */
    @JsonProperty("TradeAmount")
    private Double tradeAmount;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 积分
     */
    @JsonProperty("Score")
    private Integer score;

    /**
     * 积分事件
     */
    @JsonProperty("ScoreEvent")
    private Integer scoreEvent;
}
