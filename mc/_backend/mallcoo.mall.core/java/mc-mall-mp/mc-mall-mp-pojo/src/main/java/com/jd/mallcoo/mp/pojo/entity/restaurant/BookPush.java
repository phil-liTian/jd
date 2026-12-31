package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 预定推送
 */
@Data
@Document(collection = "BookPush")
public class BookPush {

    @Id
    private String id;

    @Field("ShopBookID")
    private Long shopBookID;

    @Field("ThirdPartyShopID")
    private String thirdPartyShopID;

    @Field("Status")
    private Integer status;

    @Field("Time")
    private Long time;

    /**
     * 排号平台
     * <p>枚举类型: QueuePlatForm</p>
     */
    @Field("Platform")
    private Integer platform;

    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 0：未处理，1：已处理，2：已忽略
     */
    @Field("RecordStatus")
    private Integer recordStatus;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public BookPush() {
        this.createTime = LocalDateTime.now();
    }
}
