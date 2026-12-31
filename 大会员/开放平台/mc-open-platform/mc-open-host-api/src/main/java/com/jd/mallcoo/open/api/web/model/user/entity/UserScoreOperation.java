package com.jd.mallcoo.open.api.web.model.user.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户积分操作表
 * 转换自 C# Mc.OpenPlatform.Entity.User.UserScoreOperation
 * 主键 ID = MD5(TransID + AppID)
 */
@Data
@Document(collection = "UserScoreOperation")
public class UserScoreOperation {

    /**
     * 主键 = MD5(TransID + AppID)
     */
    @Id
    @Field("_id")
    private String id;

    /**
     * 应用ID
     */
    @Field("AppID")
    private String appID;

    /**
     * 事物ID（当前应用下不得重复，保证提交的唯一性）
     */
    @Field("TransID")
    private String transID;

    /**
     * 猫酷交易ID
     */
    @Field("TradeID")
    private String tradeID;

    /**
     * 开放平台用户ID
     */
    @Field("OpenUserID")
    private String openUserID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 积分事件 (ScoreEvent.value)
     */
    @Field("ScoreEvent")
    private Integer scoreEvent;

    /**
     * 操作类型 (ScoreOperationType.value)
     */
    @Field("Type")
    private Integer type;

    /**
     * 接口名称
     */
    @Field("APIName")
    private String apiName;

    /**
     * 积分
     */
    @Field("Score")
    private Integer score;

    /**
     * 是否成功
     */
    @Field("IsSuccess")
    private Boolean isSuccess;

    /**
     * 成功时间
     */
    @Field("SuccessTime")
    private LocalDateTime successTime;

    /**
     * 错误描述
     */
    @Field("ErrorDesc")
    private String errorDesc;
}
