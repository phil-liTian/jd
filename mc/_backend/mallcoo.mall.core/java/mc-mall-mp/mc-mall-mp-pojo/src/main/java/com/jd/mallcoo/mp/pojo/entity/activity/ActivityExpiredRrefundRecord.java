package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动自动退款任务记录
 */
@Data
@Document(collection = "ActivityExpiredRrefundRecord")
public class ActivityExpiredRrefundRecord implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 订单ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 自动过期退款时间
     */
    @Field("AutoExpiredTime")
    private LocalDateTime autoExpiredTime;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID = 0L;

    /**
     * 任务执行时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 执行结果
     */
    @Field("ExecuteStatus")
    private Integer executeStatus;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 构造
     */
    public ActivityExpiredRrefundRecord() {
        this.shopID = 0L;
        this.createTime = LocalDateTime.now();
    }
}
