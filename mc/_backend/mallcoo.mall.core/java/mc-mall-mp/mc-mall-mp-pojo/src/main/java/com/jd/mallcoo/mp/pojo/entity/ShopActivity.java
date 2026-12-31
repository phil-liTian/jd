package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户与活动关联信息表
 */
@Data
@Document(collection = "ShopActivity")
public class ShopActivity implements IEntity<String> {

    /**
     * 商户活动ID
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
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 卡券规则ID
     */
    @Field("CVRID")
    private Long cvrid;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmid;

    /**
     * 业务有效期开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 业务有效期结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 状态（已废弃，请不要使用）
     */
    @Field("Status")
    private Integer status;

    public ShopActivity() {
        this.status = Status.Normal.getCode();
    }
}
