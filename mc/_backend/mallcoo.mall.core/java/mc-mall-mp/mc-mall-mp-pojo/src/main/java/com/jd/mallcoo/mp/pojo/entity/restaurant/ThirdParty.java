package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 第三方
 */
@Data
@Document(collection = "ThirdParty")
public class ThirdParty {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 平台APPkey
     */
    @Field("AppKey")
    private String appKey;

    /**
     * 平台密钥
     */
    @Field("Secret")
    private String secret;

    /**
     * 排号平台
     * <p>枚举类型: QueuePlatForm</p>
     */
    @Field("QueuePlatForm")
    private Integer queuePlatForm;

    public ThirdParty() {
        this.updateTime = LocalDateTime.now();
        this.createTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
    }
}
