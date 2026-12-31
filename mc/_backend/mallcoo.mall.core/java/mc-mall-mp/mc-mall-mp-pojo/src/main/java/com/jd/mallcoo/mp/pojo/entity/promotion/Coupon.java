package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 我领取的优惠券
 */
@Data
@Document(collection = "Coupon")
public class Coupon implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 所在商城ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 优惠券ID
     */
    @Field("RefID")
    private Long refID;

    /**
     * 领取人ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 优惠名称
     */
    @Field("PromotionName")
    private String promotionName;

    /**
     * 时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
