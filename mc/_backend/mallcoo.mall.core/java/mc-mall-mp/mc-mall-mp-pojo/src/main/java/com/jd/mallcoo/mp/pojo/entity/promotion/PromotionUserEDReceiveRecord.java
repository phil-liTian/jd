package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 优惠每人每日领取统计
 */
@Data
@Document(collection = "PromotionUserEDReceiveRecord")
public class PromotionUserEDReceiveRecord implements IEntity<String> {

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
     * 优惠ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmid;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 领取数量
     */
    @Field("Count")
    private Integer count;

    /**
     * 时间戳
     */
    @Field("TimeStamp")
    private Long timeStamp;
}
