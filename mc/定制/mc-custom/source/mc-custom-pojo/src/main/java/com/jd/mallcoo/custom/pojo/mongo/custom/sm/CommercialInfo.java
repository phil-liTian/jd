package com.jd.mallcoo.custom.pojo.mongo.custom.sm;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
public class CommercialInfo {
    /**
     * 业态名称
     */
    @Field("Commercial")
    private  String commercial;
    /**
     * 消费次数
     */
    @Field("ConsumeCount")
    private  long consumeCount;

    public String getCommercial() {
        return commercial;
    }

    public void setCommercial(String commercial) {
        this.commercial = commercial;
    }

    public long getConsumeCount() {
        return consumeCount;
    }

    public void setConsumeCount(long consumeCount) {
        this.consumeCount = consumeCount;
    }
}
