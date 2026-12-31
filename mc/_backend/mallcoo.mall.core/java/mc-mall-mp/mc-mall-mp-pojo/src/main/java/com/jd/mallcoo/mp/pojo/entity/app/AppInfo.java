package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * App 信息
 */
@Data
@Document(collection = "AppInfo")
public class AppInfo implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 操作系统类型
     */
    @Field("OSType")
    private Integer osType;

    /**
     * ProjectApp（项目APP信息配置）ID
     */
    @Field("ProjectAppID")
    private Long projectAppID;

    /**
     * 推送Key
     */
    @Field("PushKey")
    private String pushKey;

    /**
     * 推送Secret
     */
    @Field("PushSecret")
    private String pushSecret;

    /**
     * App文件最终下载地址
     */
    @Field("AppUrl")
    private String appUrl;

    /**
     * update站点下载地址
     */
    @Field("UpdateDownloadUrl")
    private String updateDownloadUrl;

    /**
     * IOS证书
     */
    @Field("Certificate")
    private byte[] certificate;

    @Field("ApnsCerts")
    private List<ApnsProviderConfig> apnsCerts;

    /**
     * 是否开发者证书
     */
    @Field("IsDeveloper")
    private Boolean isDeveloper;

    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;
}