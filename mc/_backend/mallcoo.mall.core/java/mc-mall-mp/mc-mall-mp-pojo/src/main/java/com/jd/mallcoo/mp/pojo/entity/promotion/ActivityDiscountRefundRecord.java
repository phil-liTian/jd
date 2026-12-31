package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动优惠核心退款
 */
@Data
@Document(collection = "ActivityDiscountRefundRecord")
public class ActivityDiscountRefundRecord implements IAutoIncr<Long> {

    /**
     * 自增主键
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
     * 类型
     */
    @Field("BusiType")
    private Integer busiType;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 订单ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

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
     * 任务状态
     * <p>枚举类型: PromotionTaskStatus</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 任务执行时间
     */
    @Field("ExecuteTime")
    private LocalDateTime executeTime;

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

    public ActivityDiscountRefundRecord() {
        this.tryCount = 3;
        this.createTime = LocalDateTime.now();
    }
}
