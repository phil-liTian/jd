package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动优惠券适用商户更新任务
 */
@Document(collection = "ActivityCouponTask")
public class ActivityCouponTask implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 获取自增ID
     *
     * @return 自增ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置自增ID
     *
     * @param id 自增ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 类型【1、活动；2、优惠】
     */
    @Field("Type")
    private Integer type;

    /**
     * 活动优惠ID
     */
    @Field("ActID")
    private Long actID;

    /**
     * 重试次数
     */
    @Field("TryCount")
    private Integer tryCount;

    /**
     * 任务状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public ActivityCouponTask() {
        this.type = 1;
        this.tryCount = 3;
        this.status = 1;
        this.createTime = LocalDateTime.now();
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getActID() {
        return actID;
    }

    public void setActID(Long actID) {
        this.actID = actID;
    }

    public Integer getTryCount() {
        return tryCount;
    }

    public void setTryCount(Integer tryCount) {
        this.tryCount = tryCount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
