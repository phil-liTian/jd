package com.jd.mallcoo.custom.mp.contract.request.huaxi;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-05-30
 */
public class UpdateOwnerStatusRequest extends BaseIdRequest {
    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status;


    @JsonProperty("CardTypeId")
    private Integer cardTypeId;


    @JsonProperty("CardTypeTitle")
    private String cardTypeTitle;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Integer getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Integer cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }
}
