package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动订单退款任务
 */
@Data
@Document(collection = "PromotionRefundOrderTask")
public class PromotionRefundOrderTask implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * UID
     */
    @Field("UID")
    private Long uid;

    /**
     * 订单ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 活动id
     */
    @Field("ActivityID")
    private Long activityID;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}