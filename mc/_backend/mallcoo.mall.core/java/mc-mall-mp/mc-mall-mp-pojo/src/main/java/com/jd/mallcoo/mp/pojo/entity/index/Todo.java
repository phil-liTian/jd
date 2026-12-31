package com.jd.mallcoo.mp.pojo.entity.index;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 待处理事项
 */
@Data
@Document(collection = "Todo")
public class Todo implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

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
     * 跳转链接
     */
    @Field("Url")
    private String url;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @Field("CreaterID")
    private Long createrId;

    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 更新人ID
     */
    @Field("UpdatorID")
    private Long updatorId;

    /**
     * 更新人
     */
    @Field("Updator")
    private String updator;
}