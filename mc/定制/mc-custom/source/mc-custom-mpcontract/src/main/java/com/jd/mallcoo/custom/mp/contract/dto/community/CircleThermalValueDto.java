package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CircleThermalValueDto {
    /**
     *塘订阅量
     */
    @JsonProperty(value = "SubscriptionCount")
    private int subscriptionCount;
    /**
     * 塘里所有帖子热力值的总和
     */
    @JsonProperty(value = "PostThermalValue")
    private int postThermalValue;

    public int getSubscriptionCount() {
        return subscriptionCount;
    }

    public void setSubscriptionCount(int subscriptionCount) {
        this.subscriptionCount = subscriptionCount;
    }

    public int getPostThermalValue() {
        return postThermalValue;
    }

    public void setPostThermalValue(int postThermalValue) {
        this.postThermalValue = postThermalValue;
    }
}
