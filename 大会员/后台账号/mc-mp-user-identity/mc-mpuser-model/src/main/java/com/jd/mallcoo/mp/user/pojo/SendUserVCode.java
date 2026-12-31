package com.jd.mallcoo.mp.user.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Date;

/**
 * 后台用户发送短信实体类
 *
 * @author damon
 * @date 2020-08-12
 */
@Data
@Document(collection = "SendUserVCode")
public class SendUserVCode extends EntityBase {

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 验证码
     */
    @Field("VCode")
    private String code;

    /**
     * 发送内容
     */
    @Field("Content")
    private String content;

    /**
     * 发送结果
     */
    @Field("SendResult")
    private String sendResult;

    /**
     * 验证时间(有效期)
     */
    @Field("ExpiredTime")
    private Date expiredTime;
}
