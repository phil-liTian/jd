package com.jd.paas.custom.mp.contract.response.dto.point;

public class UpdateIntegralDeductionRuleResponse {
    private boolean success;
    private String message;
    private String cardTitles;
    private String shopNames;

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getCardTitles() {
        return cardTitles;
    }

    public void setCardTitles(String cardTitles) {
        this.cardTitles = cardTitles;
    }

    public String getShopNames() {
        return shopNames;
    }

    public void setShopNames(String shopNames) {
        this.shopNames = shopNames;
    }
}
