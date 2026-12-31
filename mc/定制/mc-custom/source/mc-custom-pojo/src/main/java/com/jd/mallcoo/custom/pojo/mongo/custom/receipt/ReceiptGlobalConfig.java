package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小票积分全局配置
 */
@Document(collection = "ReceiptGlobalConfig")
public class ReceiptGlobalConfig extends BaseMallIdEntity {

    /**
     * 统计类型（时间维度）
     * 每日、每周、每月、每季度、每年
     */
    @Field("StatisticsType")
    private Integer statisticsType;

    /**
     * 限制次数
     * 在指定时间维度内的限制次数
     */
    @Field("LimitCount")
    private Integer limitCount;

    public Integer getStatisticsType() {
        return statisticsType;
    }

    public void setStatisticsType(Integer statisticsType) {
        this.statisticsType = statisticsType;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }
}