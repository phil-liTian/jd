package com.jd.mallcoo.sms.center.pojo.mongo;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-08-07
 * 验证码code
 */
@Document(collection = "SmsVCode")
public class SmsVCode  {
    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 商场ID
     */
    @Field(DBConst.MAll_ID)
    private long mallId;

    /**
     * code
     */
    @Field("Code")
    private String code;

    /**
     * 内容
     * 默认内容：尊敬的用户，您的验证码是{0}，30分钟内有效。为保障账户安全，请勿泄露。
     */
    @Field("Content")
    private String content;

    /**
     * 手机号
     */
    @Field("Mobile")
    private  String mobile;
    /**
     * 业主类型
     */
    @Field("BusinessType")
    private String  businessType;
    /**
     * 记录创建时间
     */
    @Field(DBConst.CREATE_TIME)
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime createTime;

    /**
     * 失效时间
     */
    @Field("ExpireTime")
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime expireTime;

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBusinessType() {
        return businessType;
    }

    public void setBusinessType(String businessType) {
        this.businessType = businessType;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }
}
