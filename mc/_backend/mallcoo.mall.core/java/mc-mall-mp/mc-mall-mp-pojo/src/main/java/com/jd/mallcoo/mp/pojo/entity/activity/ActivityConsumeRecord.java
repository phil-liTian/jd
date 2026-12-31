package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动券监听记录
 */
@Data
@Document(collection = "ActivityConsumeRecord")
public class ActivityConsumeRecord implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;
    


    /**
     * 监听类型【1、核销；2、撤销】
     */
    @Field("ConsumeType")
    private Integer consumeType;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 监听数据json
     */
    @Field("NotifyInfoJson")
    private String notifyInfoJson;

    /**
     * 时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
