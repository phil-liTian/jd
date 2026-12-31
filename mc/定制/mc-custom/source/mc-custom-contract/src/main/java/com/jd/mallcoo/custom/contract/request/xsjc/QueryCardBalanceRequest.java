package com.jd.mallcoo.custom.contract.request.xsjc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-12
 */
public class QueryCardBalanceRequest extends BaseMallIDRequest {
    /**
     * 卡号
     */
    @JsonProperty("CardCode")
    private  String cardCode;

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }
}
