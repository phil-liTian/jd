package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 临时认证票据
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 9:54
 */
@Data
@Document(collection = "TempAuthTicket")
public class TempAuthTicket {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 票据
     */
    @Field("Ticket")
    private String ticket;

    /**
     * 用户ID
     */
    @Field("UID")
    private long userId;

    /**
     * 站点ID（1.CMS站点）
     */
    @Field("SiteID")
    private int siteId;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 过期时间（秒）
     */
    @Field("Timeout")
    private long timeout;


    /**
     * 默认构造
     */
    public TempAuthTicket() {
        updateTime = LocalDateTime.now();
    }
}
