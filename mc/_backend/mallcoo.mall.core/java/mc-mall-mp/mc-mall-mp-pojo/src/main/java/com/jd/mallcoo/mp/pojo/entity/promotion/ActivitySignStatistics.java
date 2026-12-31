package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动报名次数统计
 */
@Data
@Document(collection = "ActivitySignStatistics")
public class ActivitySignStatistics implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 统计类型【1、活动下；2、场次下】
     */
    @Field("StatisticsType")
    private Integer statisticsType;

    /**
     * 场次ID【场次ID等于0时，代表是统计整个活动的报名次数】
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 场次开始时间
     */
    @Field("SessionStartTime")
    private LocalDateTime sessionStartTime;

    /**
     * 场次结束时间
     */
    @Field("SessionEndTime")
    private LocalDateTime sessionEndTime;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 报名次数
     */
    @Field("Count")
    private Integer count;
}
