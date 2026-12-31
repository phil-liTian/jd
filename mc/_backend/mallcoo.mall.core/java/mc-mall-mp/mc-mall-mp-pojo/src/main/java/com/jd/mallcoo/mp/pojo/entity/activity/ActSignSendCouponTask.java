package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动报名异步发券任务
 */
@Data
@Document(collection = "ActSignSendCouponTask")
public class ActSignSendCouponTask implements IAutoIncr<Long> {

    /**
     * 编号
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
     * 重试次数剩余次数
     */
    @Field("RetryOverCount")
    private Integer retryOverCount;

    /**
     * 任务状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 是否授权【默认未授权】
     */
    @Field("IsEmpower")
    private Boolean isEmpower;

    /**
     * 授权值
     */
    @Field("AuthApplyID")
    private String authApplyID;

    /**
     * 是否已写入hangFire 【0:未写入；1、已写入】
     */
    @Field("IsWriteToHangFire")
    private Integer isWriteToHangFire;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造
     */
    public ActSignSendCouponTask() {
        this.status = 1;
        this.createTime = LocalDateTime.now();
        this.isWriteToHangFire = 0;
        this.isEmpower = false;
    }
}
