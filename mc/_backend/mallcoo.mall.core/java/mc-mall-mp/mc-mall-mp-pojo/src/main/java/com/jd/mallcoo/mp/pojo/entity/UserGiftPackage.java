package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户礼包关系表
 */
@Data
@Document(collection = "UserGiftPackage")
public class UserGiftPackage {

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
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 大礼包类型
     * <p>枚举类型: GiftPackageType</p>
     */
    @Field("GiftPackageType")
    private Integer giftPackageType;

    /**
     * 大礼包名称
     */
    @Field("GiftPackageName")
    private String giftPackageName;

    /**
     * 大礼包ID
     */
    @Field("GiftPackageID")
    private Long giftPackageID;

    /**
     * 大礼包关联优惠ID
     */
    @Field("GiftPackageRefID")
    private Long giftPackageRefID;

    /**
     * 是否已领取
     */
    @Field("IsGet")
    private Boolean isGet;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 领取时间
     */
    @Field("GetTime")
    private LocalDateTime getTime;

    public UserGiftPackage() {
        this.createTime = LocalDateTime.now();
    }
}
