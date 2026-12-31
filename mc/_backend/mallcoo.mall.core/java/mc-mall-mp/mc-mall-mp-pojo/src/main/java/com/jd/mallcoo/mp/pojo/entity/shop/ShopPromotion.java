package com.jd.mallcoo.mp.pojo.entity.shop;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户优惠表
 */
@Data
@Document(collection = "ShopPromotion")
public class ShopPromotion implements IEntity<String> {

    /**
     * 商户优惠ID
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
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 卡券规则ID
     */
    @Field("CVRID")
    private Long cvrid;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmid;

    /**
     * 业务有效期开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 业务有效期结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}