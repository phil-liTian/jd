package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 报名发券记录
 */
@Data
@Document(collection = "ActSignSendCouponRecord")
public class ActSignSendCouponRecord implements IEntity<String> {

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
     * 任务状态【1、成功；2、失败；】
     */
    @Field("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Remark")
    private String remark;

    /**
     * 任务创建时间
     */
    @Field("TaskCreateTime")
    private LocalDateTime taskCreateTime;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
