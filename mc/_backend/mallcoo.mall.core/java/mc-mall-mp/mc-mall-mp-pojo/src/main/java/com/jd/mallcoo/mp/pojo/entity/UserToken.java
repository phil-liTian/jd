package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户令牌
 */
@Data
@Document(collection = "UserToken")
public class UserToken implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * token类型
     */
    @Field("Type")
    private Integer type;

    /**
     * token
     */
    @Field("Token")
    private String token;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public UserToken() {
    }
}
