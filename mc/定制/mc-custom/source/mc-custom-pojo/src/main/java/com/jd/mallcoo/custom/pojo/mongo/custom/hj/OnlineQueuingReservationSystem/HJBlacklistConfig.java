package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 荟聚 黑名单 配置
 */
@Document(collection = "HJBlacklistConfig")
public class HJBlacklistConfig extends BaseMallIdEntity {

    /**
     * 黑名单客服
     */
    @Field(value = "CustomerService")
    private String customerService;

    /**
     * 过号次数上限
     */
    @Field(value = "MissedCallLimit")
    private int missedCallLimit;

    /**
     * 限制排号次数（月）
     */
    @Field(value = "QueueRestrictionCount")
    private int queueRestrictionCount;

    /**
     * 一般违规限制次数（月）
     */
    @Field(value = "MinorViolationLimit")
    private int minorViolationLimit;

    /**
     * 严重违规限制次数（月）
     */
    @Field(value = "SeriousViolationLimit")
    private int seriousViolationLimit;

    public int getMissedCallLimit() {
        return missedCallLimit;
    }

    public void setMissedCallLimit(int missedCallLimit) {
        this.missedCallLimit = missedCallLimit;
    }

    public int getQueueRestrictionCount() {
        return queueRestrictionCount;
    }

    public void setQueueRestrictionCount(int queueRestrictionCount) {
        this.queueRestrictionCount = queueRestrictionCount;
    }

    public int getMinorViolationLimit() {
        return minorViolationLimit;
    }

    public void setMinorViolationLimit(int minorViolationLimit) {
        this.minorViolationLimit = minorViolationLimit;
    }

    public int getSeriousViolationLimit() {
        return seriousViolationLimit;
    }

    public void setSeriousViolationLimit(int seriousViolationLimit) {
        this.seriousViolationLimit = seriousViolationLimit;
    }

    public String getCustomerService() {
        return customerService;
    }

    public void setCustomerService(String customerService) {
        this.customerService = customerService;
    }
}