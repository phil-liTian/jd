package com.jd.mallcoo.custom.pojo.mongo.custom.henglong;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

public class SearchBonusBand implements Serializable {

    /*描述*/
    @Field(value = "Describe")
    private String describe;

    /*最小积分*/
    @Field(value = "MinBonus")
    private Integer minBonus;

    /*最大积分*/
    @Field(value = "MaxBonus")
    private Integer maxBonus;

    public String getDescribe() {
        return describe;
    }

    public void setDescribe(String describe) {
        this.describe = describe;
    }

    public Integer getMinBonus() {
        return minBonus;
    }

    public void setMinBonus(Integer minBonus) {
        this.minBonus = minBonus;
    }

    public Integer getMaxBonus() {
        return maxBonus;
    }

    public void setMaxBonus(Integer maxBonus) {
        this.maxBonus = maxBonus;
    }
}
