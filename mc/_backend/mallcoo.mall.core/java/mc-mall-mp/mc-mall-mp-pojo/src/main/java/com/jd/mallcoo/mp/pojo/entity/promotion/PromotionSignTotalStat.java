package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 累计活动报名及核销统计
 */
@Data
@Document(collection = "PromotionSignTotalStat")
public class PromotionSignTotalStat implements IEntity<String> {

    /**
     * 自动增长列
     */
    @Id
    private String id;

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
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 报名数量
     */
    @Field("SignCount")
    private Long signCount;

    /**
     * 核销数量
     */
    @Field("Count")
    private Long count;

    /**
     * 统计类型
     */
    @Field("StatType")
    private String statType;

    /**
     * 更新日期
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}