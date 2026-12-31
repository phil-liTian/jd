package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 企微配置规则
 */
@Document(collection = "EnterpriseConfigRule")
public class EnterpriseConfigRule extends IncBaseEntity {

    /**
     *
     */
    @Field("MallId")
    private long mallId;

    /**
     * 配置ID
     */
    @Field("BusinessConfigId")
    private long businessConfigId;

    /**
     *
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 有效期类型
     */
    @Field("PeriodType")
    private Integer periodType;

    /**
     * 展示开始时间
     */
    @Field("ShowBeginTime")
    private LocalDateTime showBeginTime;

    /**
     * 展示结束时间
     */
    @Field("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private boolean isDel;


    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public Integer getPeriodType() {
        return periodType;
    }

    public void setPeriodType(Integer periodType) {
        this.periodType = periodType;
    }

    public LocalDateTime getShowBeginTime() {
        return showBeginTime;
    }

    public void setShowBeginTime(LocalDateTime showBeginTime) {
        this.showBeginTime = showBeginTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public boolean getIsDel() {
        return isDel;
    }

    public void setIsDel(boolean isDel) {
        this.isDel = isDel;
    }
}