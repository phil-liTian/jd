package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动订阅消息提醒历史
 */
@Data
@Document(collection = "ActivityRemindHistory")
public class ActivityRemindHistory implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 提醒ID
     */
    @Field("RemindID")
    private Long remindID;

    /**
     * 是否及时【true:是；false:否】
     */
    @Field("IsTimely")
    private Boolean isTimely;

    /**
     * 提醒类型【1、报名开始提醒；2、活动开始提醒；3、报名成功提醒；4、报名失败提醒；】
     */
    @Field("RemindType")
    private Integer remindType;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 活动ID
     */
    @Field("ActivityID")
    private Long activityID;

    /**
     * 是否需要报名
     */
    @Field("IsNeedSign")
    private Boolean isNeedSign;

    /**
     * 推送人
     */
    @Field("UserID")
    private Long userID;

    /**
     * 预计推送时间
     */
    @Field("EstimateTime")
    private LocalDateTime estimateTime;

    /**
     * 推送时间
     */
    @Field("SendTime")
    private LocalDateTime sendTime;

    /**
     * 重试次数（默认3次）
     */
    @Field("TryCount")
    private Integer tryCount;

    /**
     * 重试次数剩余次数
     */
    @Field("RetryOverCount")
    private Integer retryOverCount;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public ActivityRemindHistory() {
        this.createTime = LocalDateTime.now();
    }
}
