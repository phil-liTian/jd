package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 黑名单规则请求类
 */
@ApiModel("黑名单规则请求")
public class BlacklistConfigRequest extends BaseMallIDRequest {

    /**
     * 黑名单客服
     */
    @ApiModelProperty(value = "黑名单客服")
    private String customerService;
    
    @ApiModelProperty("过号次数上限")
    private int missedCallLimit;

    @ApiModelProperty("限制排号周期（月）")
    private int queueRestrictionCount;

    @ApiModelProperty("一般违规限制周期（月）")
    private int minorViolationLimit;

    @ApiModelProperty("严重违规限制周期（月）")
    private int seriousViolationLimit;


    public String getCustomerService() {
        return customerService;
    }

    public void setCustomerService(String customerService) {
        this.customerService = customerService;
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