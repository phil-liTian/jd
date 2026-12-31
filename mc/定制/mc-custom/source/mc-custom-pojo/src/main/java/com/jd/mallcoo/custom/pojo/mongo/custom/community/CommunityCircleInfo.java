package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
public class CommunityCircleInfo {
    /**
     * 塘ID
     */
    @Field(value = "Id")
    private long id;
    /**
     * 塘名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 塘编号
     */
    @Field(value = "CircleNo")
    private String circleNo;

    public CommunityCircleInfo(long id, String name,String circleNo) {
        this.id = id;
        this.name = name;
        this.circleNo=circleNo;
    }

    public CommunityCircleInfo() {
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
