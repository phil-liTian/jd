package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户领券机会表
 */
@Data
@Document(collection = "UserCoupon")
public class UserCoupon implements IEntity<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;



    /**
     * 交易ID
     */
    @Field("TranID")
    private String tranID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 券规则ID
     */
    @Field("CouponRuleID")
    private Long couponRuleID;

    /**
     * 投放ID
     */
    @Field("LaunchID")
    private Long launchID;

    /**
     * 券ID
     */
    @Field("CouponID")
    private Long couponID;

    /**
     * 业务类型（1：签到，2：XXXXXXXX,需要使用发券功能业务再拓展）
     */
    @Field("BusinessType")
    private Integer businessType;

    /**
     * 是否领取
     */
    @Field("CouponIsGet")
    private Boolean couponIsGet;

    /**
     * 关联ID
     */
    @Field("RefID")
    private String refID;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    public UserCoupon() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = 0;
    }
}
