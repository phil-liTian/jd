package com.jd.paas.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

public class BaseGroupIDEntity extends BaseEntity{

    @Field("MallID")
    private Long mallID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    @Field("GroupID")
    private Long groupID;

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }
}
