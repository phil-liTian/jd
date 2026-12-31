package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动优惠券适用商户更新任务记录
 */
@Data
@Document(collection = "ActivityCouponTaskRecord")
public class ActivityCouponTaskRecord implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;
    


    /**
     * 任务ID
     */
    @Field("ActCouponTask")
    private Long actCouponTask;

    /**
     * 状态【1、正常；2、失败】
     */
    @Field("Status")
    private Integer status;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
