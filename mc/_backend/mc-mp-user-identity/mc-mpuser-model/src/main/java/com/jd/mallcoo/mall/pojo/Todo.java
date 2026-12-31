package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @auth xyy
 * @date 2020-09-12
 */
@Data
@Document(collection = "Todo")
public class Todo {
    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 所属类型
     */
    @Field("Code")
    private String code;
    /**
     * 事项名称
     */
    @Field("Name")
    private String name;

    /**
     * 事项描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 跳转连接
     */
    @Field("Url")
    private String url;

    /**
     * 跳转连接
     */
    @Field("Status")
    private int status;

    /**
     * 创建人ID
     */
    @Field("CreaterID")
    private long createrId;
    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;
    /**
     * 创建人
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("UpdatorID")
    private long updatorId;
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

    public Todo() {
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
        status = 1;
    }
}
