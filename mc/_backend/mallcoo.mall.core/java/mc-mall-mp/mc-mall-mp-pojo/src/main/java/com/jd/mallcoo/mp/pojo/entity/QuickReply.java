package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 快捷回复
 */
@Data
@Document(collection = "QuickReply")
public class QuickReply {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("ReplyType")
    private String replyType;

    @Field("ReplyContent")
    private String replyContent;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public QuickReply() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}