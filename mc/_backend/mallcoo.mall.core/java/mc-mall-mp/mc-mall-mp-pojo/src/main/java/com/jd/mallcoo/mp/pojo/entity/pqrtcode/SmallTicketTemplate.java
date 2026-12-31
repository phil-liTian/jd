package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 小票模板表
 */
@Data
@Document(collection = "SmallTicketTemplate")
public class SmallTicketTemplate implements IAutoIncr<Long> {

    /**
     * 小票模板ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 纸张模版ID
     */
    @Field("PTID")
    private Long paperTemplateID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 模板类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 模板名称
     */
    @Field("Name")
    private String name;

    /**
     * 模板图片
     */
    @Field("Img")
    private String img;

    /**
     * 模板key(模板固定，与之对应)
     */
    @Field("TempKey")
    private String tempKey;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 状态
     */
    @Field("State")
    private Integer state;
}