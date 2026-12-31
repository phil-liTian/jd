package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动循环周期多场次场次调整记录
 */
@Data
@Document(collection = "ActivityCycleAutoRecord")
public class ActivityCycleAutoRecord implements IEntity<String> {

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
    @Field("ActID")
    private Long actID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 1、初始；2、新增；3、减少；4、过期；
     */
    @Field("OperateType")
    private Integer operateType;

    /**
     * 增减数量
     */
    @Field("Count")
    private Integer count;

    /**
     * 描述
     */
    @Field("Remark")
    private String remark;

    /**
     * 时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     *
     */
    public ActivityCycleAutoRecord() {
        this.createTime = LocalDateTime.now();
    }
}
