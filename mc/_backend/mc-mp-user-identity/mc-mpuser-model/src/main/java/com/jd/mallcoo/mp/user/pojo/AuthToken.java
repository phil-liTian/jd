package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.aggregation.ConvertOperators;
import org.springframework.data.mongodb.core.aggregation.DateOperators;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.Calendar;
import java.util.Date;

/**
 * 认证令牌
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/12 19:17
 */
@Data
@Document(collection = "AuthToken")
public class AuthToken {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * Token
     */
    @Field("Token")
    private String token;

    /**
     * 用户ID
     */
    @Field("UID")
    private long uId;

    /**
     * 站点ID（1.CMS站点）
     */
    @Field("SiteID")
    private Integer siteID;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 过期时间（秒）
     */
    @Field("Timeout")
    private long timeout;


    /**
     * 构造函数
     */
    public AuthToken() {
        updateTime = LocalDateTime.now();
        timeout = GetDefaultTimeout();
    }

    /**
     * 获取默认过期时间
     */
    public long GetDefaultTimeout() {
        return 30 * 24 * 60 * 60;
    }
}
