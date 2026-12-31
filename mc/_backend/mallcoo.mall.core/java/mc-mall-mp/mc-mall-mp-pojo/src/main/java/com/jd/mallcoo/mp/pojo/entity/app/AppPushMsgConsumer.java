package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * App 推送消息消费者信息
 */
@Data
@Document(collection = "AppPushMsgConsumer")
public class AppPushMsgConsumer implements IEntity<String> {

    /**
     * 唯一标识，有用户和无用户都可以记录。
     * 唯一标识由设备IMEI和AppId与MallID组成
     */
    @Id
    private String id;

    /**
     * UUId，应用生成
     */
    @Field("UUId")
    private String uuId;

    /**
     * 集团Id
     */
    @Field("ProjectConfigId")
    private Long projectConfigId;

    /**
     * 用户唯一标识，可为null。
     */
    @Field("UserId")
    private Long userId;

    /**
     * app唯一标识,不能为null
     */
    @Field("AppInfoId")
    private Long appInfoId;

    /**
     * 设备唯一标识,不能为null
     */
    @Field("IMEI")
    private String imei;

    /**
     * DeviceToken 由服务提供方生成变记录，同一个IMEI设备token都有可能变化
     * token有必要check和update
     */
    @Field("DeviceToken")
    private String deviceToken;

    /**
     * 最后一次更新时间
     */
    @Field("LastActiveTime")
    private LocalDateTime lastActiveTime;

    /**
     * 操作系统类型
     */
    @Field("OSType")
    private Integer osType;

    /**
     * 集团App配置ID
     */
    @Field("ProjectAppId")
    private Long projectAppId;

    /**
     * 当前登录商场ID
     */
    @Field("MallId")
    private Long mallId;

    /**
     * 证书类型
     */
    @Field("CertType")
    private Integer certType;
}