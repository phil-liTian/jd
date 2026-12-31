package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动退款单任务表
 */
@Data
@Document(collection = "ActivityRefundTask")
public class ActivityRefundTask implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 任务编号【用于退款回调查找数据】
     */
    @Field("TaskNo")
    private String taskNo;

    /**
     * 订单ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 报名记录ID
     */
    @Field("SignID")
    private Long signID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 是否过期退(true:过期退)
     */
    @Field("IsExpire")
    private Boolean isExpire;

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
     * 动作【需要做哪些操作】
     * <p>枚举类型: ActionType</p>
     */
    @Field("ActionType")
    private Integer actionType;

    /**
     * 动作描述
     */
    @Field("ActionTypeDesc")
    private String actionTypeDesc;

    /**
     * 订单关联编号
     */
    @Field("RefundTaskNo")
    private String refundTaskNo;

    /**
     * 任务状态
     * <p>枚举类型: PromotionTaskStatus</p>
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
     * 是否授权[默认未授权]
     */
    @Field("IsEmpower")
    private Boolean isEmpower;

    public ActivityRefundTask() {
        this.tryCount = 3;
        this.createTime = LocalDateTime.now();
        this.isEmpower = false;
    }
}
