package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 基础类
 */
@Data
public class BaseClass {

    /**
     * 创建人ID
     */
    @Field("CreaterID")
    private Long createrID;

    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 更新人
     */
    @Field("Updator")
    private String updator;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}