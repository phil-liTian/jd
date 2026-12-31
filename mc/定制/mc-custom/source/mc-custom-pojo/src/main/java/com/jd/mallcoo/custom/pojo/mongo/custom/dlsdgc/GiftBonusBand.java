package com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.UUID;

public class GiftBonusBand implements Serializable {

    /*区间标识*/
    @Field(value = "Identifier")
    private String identifier;

    /*最小积分*/
    @Field(value = "MinBonus")
    private Integer minBonus;

    /*最大积分*/
    @Field(value = "MaxBonus")
    private Integer maxBonus;

    public GiftBonusBand(Integer minBonus, Integer maxBonus) {
        this.setIdentifier(UUID.randomUUID().toString());
        this.setMinBonus(minBonus);
        this.setMaxBonus(maxBonus);
    }
    public GiftBonusBand() {
    }


    public String getIdentifier() {
        return identifier;
    }

    public void setIdentifier() {
        this.identifier = UUID.randomUUID().toString();
    }

    public void setIdentifier(String identifier) {
        this.identifier = identifier;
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
