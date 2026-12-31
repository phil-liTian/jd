package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户SNS信息
 */
@Data
@Document(collection = "UserSNSInfo")
public class UserSNSInfo implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 所在商城ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户id
     */
    @Field("UserID")
    private Long userID;

    /**
     * 各个授权SNS的唯一标识
     */
    @Field("OauthID")
    private String oauthID;

    /**
     * SNS的类别
     */
    @Field("SNSEnum")
    private Integer snsEnum;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }
}
