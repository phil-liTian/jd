package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 金光华 - 储值卡
 */
@Document(collection = "JGHStoredValueCardLog")
public class JGHStoredValueCardLog extends JGHOriginalStoredValueCardLog {

    /**
     * 储值卡活动 ID（JGHStoredValueCard 表ID）
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    /**
     * 版本号
     */
    @Field(value = "Version")
    private Integer version;

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
    }


}
