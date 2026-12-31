package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ParkDiscountPointInfoModel {
    @JsonProperty("UseScore")
    private Double useScore;

    @JsonProperty("DeductionAmount")
    private Double deductionAmount;

    public Double getUseScore() {
        return useScore;
    }

    public void setUseScore(Double useScore) {
        this.useScore = useScore;
    }

    public Double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(Double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }
}
