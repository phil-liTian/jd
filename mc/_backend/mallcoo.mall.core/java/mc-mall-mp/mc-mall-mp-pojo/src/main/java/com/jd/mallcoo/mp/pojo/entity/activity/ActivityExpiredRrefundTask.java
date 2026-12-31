package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动过期退款任务
 */
@Data
@Document(collection = "ActivityExpiredRrefundTask")
public class ActivityExpiredRrefundTask implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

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
     * 任务状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造
     */
    public ActivityExpiredRrefundTask() {
        this.shopID = 0L;
        this.createTime = LocalDateTime.now();
    }
}
