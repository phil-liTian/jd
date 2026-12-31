package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
@Document(collection = "THNationalExchangeStatistics")
public class NationalExchangeStatistics extends BaseStringEntity {

    /**
     * 活动id
     */
    @Field("MallId")
    private  long  mallId;
    /**
     * 活动id
     */
    @Field("ActivityId")
    private  long  activityId;

    /**
     * 时间
     */
    @Field("Time")
    private long   time;

    /**
     * 数量
     */
    @Field("Count")
    private long count;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getTime() {
        return time;
    }

    public void setTime(long time) {
        this.time = time;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }
}
