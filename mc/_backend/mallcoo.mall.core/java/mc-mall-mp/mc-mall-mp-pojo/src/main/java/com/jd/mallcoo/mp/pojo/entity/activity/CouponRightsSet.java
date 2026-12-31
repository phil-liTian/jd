package com.jd.mallcoo.mp.pojo.entity.activity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 券权益
 */
@Data
@Document(collection = "CouponRightsSet")
public class CouponRightsSet {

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
     * 券类型 1|代金券
     */
    @Field("CouponType")
    private Integer couponType;

    /**
     * 券使用限制  1:每天x张|2:每次(单)x张|0:不限
     */
    @Field("CouponLimitType")
    private Integer couponLimitType;

    /**
     * 券使用限制 设定每天使用张数
     */
    @Field("CouponUseNumber")
    private Integer couponUseNumber;

    /**
     * 券使用限制 设定每次使用张数
     */
    @Field("CouponUseNumberEverytime")
    private Integer couponUseNumberEverytime;

    /**
     * 是否智选
     */
    @Field("IsIntellegent")
    private Boolean isIntellegent;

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

    public CouponRightsSet() {
        this.couponType = 1;
        this.couponLimitType = 0;
        this.couponUseNumber = 0;
        this.couponUseNumberEverytime = 0;
        this.status = 1; // Status.Normal
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.isIntellegent = false;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }
}
