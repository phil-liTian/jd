package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * SNS用户事件
 */
@Data
@Document(collection = "UserSNSEvent")
public class UserSNSEvent {

    @Id
    private String id;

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
     * 微信公共账号
     */
    @Field("WeixinID")
    private String weixinID;

    /**
     * SNS的类别
     * <p>枚举类型: SNSType</p>
     */
    @Field("SNSEnum")
    private Integer snsEnum;

    /**
     * SNS事件
     * <p>枚举类型: SNSEventType</p>
     */
    @Field("Event")
    private Integer event;

    /**
     * 票据标识
     */
    @Field("Ticket")
    private String ticket;

    /**
     * 票据ID | 11000001
     */
    @Field("TicketID")
    private String ticketID;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public UserSNSEvent() {
        this.createTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
    }
}
