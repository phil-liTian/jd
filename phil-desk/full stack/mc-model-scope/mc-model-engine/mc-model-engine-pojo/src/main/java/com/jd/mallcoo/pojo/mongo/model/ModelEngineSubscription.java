package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 模型引擎订阅实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_subscription")
public class ModelEngineSubscription extends BaseEntity {
    /** 商场ID */
    @Field("mall_id")
    private Long mallId;

    /** 商场名称 */
    @Field("mall_name")
    private String mallName;

    /** 方案ID */
    @Field("plan_id")
    private Long planId;

    /** 描述 */
    @Field("description")
    private String description;

    /** 生效时间 */
    @Field("effective_time")
    private LocalDateTime effectiveTime;

    /** 状态，SubscriptionStatusEnum.code */
    @Field("status")
    private Integer status;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
