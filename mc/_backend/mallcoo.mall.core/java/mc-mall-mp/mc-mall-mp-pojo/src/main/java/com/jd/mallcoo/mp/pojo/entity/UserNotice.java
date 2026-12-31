package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户通知
 */
@Data
@Document(collection = "UserNotice")
public class UserNotice {

    @Id
    private String id;

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 消息类型
     * <p>枚举类型: NoticeType</p>
     */
    @Field("NoticeType")
    private Integer noticeType;

    /**
     * 发送时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 阅读状态(0:未读,1:已读)
     */
    @Field("ReadStatus")
    private Integer readStatus;

    /**
     * 阅读时间
     */
    @Field("ReadTime")
    private LocalDateTime readTime;

    /**
     * 默认为正常状态，删除状态不显示
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;
}
