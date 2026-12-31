package com.jd.mallcoo.custom.contract.dto.sklongstreet;

public class StepTotalResponse {
    private Long sevenSteps;
    private Long localDaySteps;
    private Double amount;

    public Long getSevenSteps() {
        return sevenSteps;
    }

    public void setSevenSteps(Long sevenSteps) {
        this.sevenSteps = sevenSteps;
    }

    public Long getLocalDaySteps() {
        return localDaySteps;
    }

    public void setLocalDaySteps(Long localDaySteps) {
        this.localDaySteps = localDaySteps;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }
}
