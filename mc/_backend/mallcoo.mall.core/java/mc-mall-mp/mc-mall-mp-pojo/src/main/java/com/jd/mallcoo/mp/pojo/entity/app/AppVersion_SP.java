package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 版本管理
 */
@Data
@Document(collection = "AppVersion_SP")
public class AppVersion_SP implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 数据渠道来源
     */
    @Field("AppDataSource")
    private Integer appDataSource;

    /**
     * ProjectAPP(项目APP信息配置)ID
     */
    @Field("ProjectAPPID")
    private Long projectAppID;

    /**
     * AppInfo(App信息)的ID
     */
    @Field("AppInfoID")
    private Long appInfoID;

    /**
     * AppInfo的Name
     */
    @Field("AppInfoName")
    private String appInfoName;

    /**
     * 版本
     */
    @Field("Version")
    private Integer version;

    /**
     * 版本名称
     */
    @Field("VersionName")
    private String versionName;

    /**
     * 升级内容
     */
    @Field("Content")
    private String content;

    /**
     * 最低版本号
     */
    @Field("MinVersion")
    private Integer minVersion;

    /**
     * 最低版本名称
     */
    @Field("MinVersionName")
    private String minVersionName;

    /**
     * 最低版升级内容
     */
    @Field("MinContent")
    private String minContent;

    /**
     * apk名称
     */
    @Field("ApkName")
    private String apkName;

    /**
     * 下载地址
     */
    @Field("URL")
    private String url;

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
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("Status")
    private Integer status;
}