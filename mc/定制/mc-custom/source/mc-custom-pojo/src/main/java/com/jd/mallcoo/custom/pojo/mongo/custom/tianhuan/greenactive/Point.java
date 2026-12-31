package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import org.springframework.data.mongodb.core.mapping.Field;

public class Point {
    @Field("PointId")
    private String pointId;
    @Field("PointName")
    private String pointName;

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }
}
