package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 券使用记录
 */
@Data
@Document(collection = "CouponUseInfo")
public class CouponUseInfo implements IEntity<String> {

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
     * 活动ID
     */
    @Field("ActivityID")
    private Long activityID;

    /**
     * UID
     */
    @Field("UID")
    private Long uid;

    /**
     * 券Code
     */
    @Field("CouponCode")
    private String couponCode;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 无参构造
     */
    public CouponUseInfo() {
        this.createTime = LocalDateTime.now();
    }

    /**
     * 构造
     */
    public CouponUseInfo(Long mallID, Long activityID, Long uid, String couponCode) {
        this.mallID = mallID;
        this.uid = uid;
        this.couponCode = couponCode;
        this.activityID = activityID;
        this.createTime = LocalDateTime.now();
    }
}
