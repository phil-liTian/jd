package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

public class BaseMallIdEntity extends BaseEntity {
    @Field("MallID")
    private Long mallid;


    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

}