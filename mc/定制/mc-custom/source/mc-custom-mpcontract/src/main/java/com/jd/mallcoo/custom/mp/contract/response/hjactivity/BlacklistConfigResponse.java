package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 黑名单规则响应类
 */
@ApiModel("黑名单规则响应")
public class BlacklistConfigResponse {

    @ApiModelProperty("ID")
    private long id;

    /**
     * 黑名单客服
     */
    @ApiModelProperty(value = "黑名单客服")
    private String customerService;
    
    @ApiModelProperty("过号次数上限")
    private int missedCallLimit;

    @ApiModelProperty("限制排号次数")
    private int queueRestrictionCount;

    @ApiModelProperty("一般违规限制次数")
    private int minorViolationLimit;

    @ApiModelProperty("严重违规限制次数")
    private int seriousViolationLimit;

    public String getCustomerService() {
        return customerService;
    }

    public void setCustomerService(String customerService) {
        this.customerService = customerService;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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
}