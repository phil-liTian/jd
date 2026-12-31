package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 星河 - 提货卡 后台配置 操作记录表
 */
@Document(collection = "XHStoredValueCardLog")
public class XHStoredValueCardLog extends XHOriginalStoredValueCardLog {

    /**
     * 提货卡活动 ID（XHStoredValueCard 表ID）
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
