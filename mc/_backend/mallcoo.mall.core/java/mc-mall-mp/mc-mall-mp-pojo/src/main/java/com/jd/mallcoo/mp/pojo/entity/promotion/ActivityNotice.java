package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动通知时间调整
 */
@Data
@Document(collection = "ActivityNotice")
public class ActivityNotice implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
     */
    @Field("FirstSendTimeType")
    private Integer firstSendTimeType;

    /**
     * 提前多少天
     */
    @Field("FirstPreDays")
    private Integer firstPreDays;

    /**
     * 什么时间推送
     */
    @Field("FirstPreTime")
    private LocalDateTime firstPreTime;

    /**
     * 提前多少小时推送【默认24小时】
     */
    @Field("FirstPreHours")
    private Integer firstPreHours;

    /**
     * 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
     */
    @Field("SendTimeType")
    private Integer sendTimeType;

    /**
     * 提前多少天
     */
    @Field("PreDays")
    private Integer preDays;

    /**
     * 什么时间推送
     */
    @Field("PreTime")
    private LocalDateTime preTime;

    /**
     * 提前多少小时推送【默认24小时】
     */
    @Field("PreHours")
    private Integer preHours;

    /**
     * 原因
     */
    @Field("Desc")
    private String desc;

    /**
     * 执行状态【1、待执行；2、执行中；3、成功；4、失败；5、无需执行；】
     */
    @Field("ExecuteStatus")
    private Integer executeStatus;

    /**
     * 执行时间
     */
    @Field("ExecuteTime")
    private LocalDateTime executeTime;

    /**
     * 执行天数【19700101-至今】
     */
    @Field("ExecuteTimeDay")
    private Long executeTimeDay;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public ActivityNotice() {
        this.createTime = LocalDateTime.now();
        this.executeStatus = 1;
        this.executeTimeDay = (System.currentTimeMillis() / (1000 * 60 * 60 * 24)) + 1;
    }
}
