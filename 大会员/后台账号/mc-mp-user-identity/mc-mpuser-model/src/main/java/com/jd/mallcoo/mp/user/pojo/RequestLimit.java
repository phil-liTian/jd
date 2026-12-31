package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 9:53
 */
@Data
@Document(collection = "RequestLimit")
public class RequestLimit {
    /**
     * ID
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

    /**
     * Module请求模块 1登录，2短信
     */
    @Field("Module")
    private int module;

    /**
     * 用户名
     */
    @Field("Username")
    private String username;

    /**
     * 用户名
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 次数
     */
    @Field("Num")
    private int num;

    /**
     * 创建时间时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 过期时间
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 更新时间，过期后的锁定时长依赖于该字段
     * DB设置ttl初始为30m
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

}
