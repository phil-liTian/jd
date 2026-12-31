package com.jd.mallcoo.open.api.web.model.sms.entity;

import com.jd.mallcoo.open.api.web.enums.SMSType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 短信验证码实体
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@Document(collection = "SMSVCode")
public class SMSVCode {

    /**
     * 短信验证码ID
     */
    @Id
    private String id;

    /**
     * 应用ID
     */
    @Field("AppID")
    private String appID;

    /**
     * 公钥
     */
    @Field("PublicKey")
    private String publicKey;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 手机号码
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 验证码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 验证码类型
     */
    @Field("SMSType")
    private SMSType smsType;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 过期时间
     */
    @Field("ExpiredTime")
    private LocalDateTime expiredTime;
}
