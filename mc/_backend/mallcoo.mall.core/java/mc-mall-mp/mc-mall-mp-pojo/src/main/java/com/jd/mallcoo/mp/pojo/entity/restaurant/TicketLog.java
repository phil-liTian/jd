package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 票据日志
 */
@Data
@Document(collection = "TicketLog")
public class TicketLog {

    @Id
    private String id;

    @Field("TicketID")
    private Long ticketID;

    @Field("ShopName")
    private String shopName;

    @Field("UID")
    private Long uid;

    @Field("UserName")
    private String userName;

    @Field("Mobile")
    private String mobile;

    @Field("IsSuccess")
    private Boolean isSuccess;

    @Field("Msg")
    private String msg;

    @Field("CreateTime")
    private LocalDateTime createTime;
}
