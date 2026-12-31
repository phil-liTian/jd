package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/10/29
 */
@Document(collection = "THNationalChangeStockRecord")
public class NationalChangeStockRecord extends BaseIDEntity {

    /**
     * 规则Id
     */
    @Field("RuleId")
    private  long ruleId;
    /**
     * 活动id
     */
    @Field("ActivityId")
    private  long activityId;
    /**
     * 库存数量
     */
    @Field("StockCount")
    private long stockCount;

    /**
     * 是否成功
     */
    @Field("IsSuccess")
    private boolean hasSuccess;
    /**
     * 备注
     */
    @Field("Remarks")
    private  String Remarks;

    public boolean isHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
    }

    public long getRuleId() {
        return ruleId;
    }

    public void setRuleId(long ruleId) {
        this.ruleId = ruleId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getStockCount() {
        return stockCount;
    }

    public void setStockCount(long stockCount) {
        this.stockCount = stockCount;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String remarks) {
        Remarks = remarks;
    }
}
