package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 会员标签
 */
@Data
@Document(collection = "MemberTag")
public class MemberTag {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("TagName")
    private String tagName;

    @Field("Content")
    private String content;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public MemberTag() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}