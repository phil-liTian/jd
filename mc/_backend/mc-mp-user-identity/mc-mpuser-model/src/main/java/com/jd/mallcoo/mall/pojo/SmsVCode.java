package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 11:55
 */
@Data
@Document(collection = "SmsVCode")
public class SmsVCode {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
    private long id;

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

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
     * 短信内容
     */
    @Field("Content")
    private String content;
    /**
     * 发送结果
     */
    @Field("SendResult")
    private String sendResult;

    /**
     * 验证码类型SmsTypeEnum
     */
    @Field("SmsType")
    private int smsType;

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
    /**
     * 验证次数
     */
    @Field("CheckNumber")
    private int checkNumber;
    /**
     * 状态
     */
    @Field("Status")
    private int status;

    /**
     * 构造函数
     */
    public SmsVCode() {
        LocalDateTime now = LocalDateTime.now();
        createTime = now;
        expiredTime = now.plusMinutes(30);
        status = 1;
        checkNumber = 0;
    }
}
