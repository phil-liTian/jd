package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

public class BJGMDiscount {

    @JsonIgnore
    @JsonProperty("StoreInfoId")
    private String storeInfoId;

    @JsonIgnore
    @JsonProperty("Grade")
    private String grade;
    @JsonProperty("GradeName")
    private String gradeName;
    @JsonProperty("Discount")
    private String discount;

    public String getStoreInfoId() {
        return storeInfoId;
    }

    public void setStoreInfoId(String storeInfoId) {
        this.storeInfoId = storeInfoId;
    }

    public String getGrade() {
        return grade;
    }

    public void setGrade(String grade) {
        this.grade = grade;
    }

    public String getGradeName() {
        return gradeName;
    }

    public void setGradeName(String gradeName) {
        this.gradeName = gradeName;
    }

    public String getDiscount() {
        return discount;
    }

    public void setDiscount(String discount) {
        this.discount = discount;
    }
}
