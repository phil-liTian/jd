package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 优惠投放每日领取统计
 */
@Data
@Document(collection = "PromotionEDReceiveRecord")
public class PromotionEDReceiveRecord implements IEntity<String> {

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
