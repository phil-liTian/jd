package com.jd.mallcoo.mp.pojo.entity.index;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新闻资讯实体
 */
@Data
@Document(collection = "News")
public class News implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("Title")
    private String title;

    @Field("Content")
    private String content;

    @Field("MallID")
    private Long mallID;

    @Field("Status")
    private Integer status;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("CategoryID")
    private Integer categoryID;

    @Field("Category")
    private String category;

    @Field("PlatformID")
    private Integer platformID;

    @Field("Platform")
    private String platform;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("UpdateUserID")
    private Long updateUserID;

    @Field("UpdateUser")
    private String updateUser;

    @Field("PubDateStart")
    private LocalDateTime pubDateStart;
}
