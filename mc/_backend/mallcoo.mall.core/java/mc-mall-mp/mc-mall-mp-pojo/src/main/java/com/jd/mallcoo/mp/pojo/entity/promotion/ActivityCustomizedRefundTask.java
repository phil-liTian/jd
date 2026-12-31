package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动定制退款任务
 */
@Data
@Document(collection = "ActivityCustomizedRefundTask")
public class ActivityCustomizedRefundTask implements IAutoIncr<Long> {

    /**
     * 编号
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
    @Field("ActivityID")
    private Long activityID;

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
     * 操作人ID
     */
    @Field("OperaterID")
    private Long operaterID;

    /**
     * 操作人账号
     */
    @Field("Operater")
    private String operater;

    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;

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
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 设置订单ID（兼容方法）
     */
    public void setOrderId(Long orderId) {
        this.orderID = orderId;
    }

    /**
     * 设置活动ID（兼容方法）
     */
    public void setActivityId(Long activityId) {
        this.activityID = activityId;
    }

    /**
     * 设置报名ID（兼容方法）
     */
    public void setSignId(Long signId) {
        this.signID = signId;
    }

    /**
     * 设置用户ID（兼容方法）
     */
    public void setUserId(Long userId) {
        this.userID = userId;
    }

    /**
     * 设置操作人ID（兼容方法）
     */
    public void setOperaterId(Long operaterId) {
        this.operaterID = operaterId;
    }

    public ActivityCustomizedRefundTask() {
        this.tryCount = 3;
        this.createTime = LocalDateTime.now();
    }
}
