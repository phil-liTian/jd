package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

public class BaseMallNameEntity extends  BaseMallIdEntity{

    @Field("MallName")
    public String mallName;

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
