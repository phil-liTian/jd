package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动订阅消息提醒
 */
@Data
@Document(collection = "ActivityRemind")
public class ActivityRemind implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 是否及时推送【true:是；false:否】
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
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 推送人
     */
    @Field("UserID")
    private Long userID;

    /**
     * 预计推送时间[报名提醒、活动开始提醒]
     */
    @Field("EstimateTime")
    private LocalDateTime estimateTime;

    /**
     * 推送时间
     */
    @Field("SendTime")
    private LocalDateTime sendTime;

    /**
     * 成功报名总次数【活动开始提醒使用】
     */
    @Field("TotalCount")
    private Integer totalCount;

    /**
     * 成功报名剩余次数【活动开始提醒使用】
     */
    @Field("RemindCount")
    private Integer remindCount;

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
     * 执行状态
     * <p>枚举类型: PromotionTaskStatus</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 是否执行完成[如果活动开始提醒剩余成功次数为0了直接改为执行完成]
     */
    @Field("IsExcuteComplete")
    private Boolean isExcuteComplete;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 授权ID
     */
    @Field("AuthApplyID")
    private String authApplyID;

    /**
     * 当前报名时间
     */
    @Field("SignTime")
    private String signTime;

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
    private String preTime;

    /**
     * 提前多少小时推送【默认24小时】
     */
    @Field("PreHours")
    private Integer preHours;

    public ActivityRemind() {
        this.createTime = LocalDateTime.now();
        this.tryCount = 3;
        this.retryOverCount = 3;
        this.isExcuteComplete = false;
        this.totalCount = 0;
        this.remindCount = 0;
    }
}
