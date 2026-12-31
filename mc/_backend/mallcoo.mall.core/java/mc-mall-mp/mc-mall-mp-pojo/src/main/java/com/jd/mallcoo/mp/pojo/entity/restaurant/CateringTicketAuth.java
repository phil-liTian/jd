package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 餐饮排号授权
 */
@Data
@Document(collection = "CateringTicketAuth")
public class CateringTicketAuth {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 授权时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
