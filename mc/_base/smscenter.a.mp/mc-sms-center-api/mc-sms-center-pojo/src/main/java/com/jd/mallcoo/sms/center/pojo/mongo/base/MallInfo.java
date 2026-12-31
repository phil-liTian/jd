package com.jd.mallcoo.sms.center.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 */
public class MallInfo {

    /**
     * 项目ID
     */
    @Field("MallId")
    private long mallId;
    /**
     * 项目名称
     */
    @Field("MallName")
    private String mallName;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
