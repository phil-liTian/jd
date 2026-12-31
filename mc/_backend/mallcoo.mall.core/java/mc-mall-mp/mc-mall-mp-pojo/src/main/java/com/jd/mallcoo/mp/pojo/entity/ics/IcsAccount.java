package com.jd.mallcoo.mp.pojo.entity.ics;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 智能客服账号表
 */
@Data
@Document(collection = "IcsAccount")
public class IcsAccount implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 机器人链接
     */
    @Field("RobotUrl")
    private String robotUrl;

    /**
     * 机器人ID
     */
    @Field("RobotId")
    private String robotId;

    /**
     * 机器人租户ID
     */
    @Field("RobotTenantId")
    private String robotTenantId;

    /**
     * 租户管理员账号
     */
    @Field("TenantAdmin")
    private String tenantAdmin;

    /**
     * 租户管理员账号密码
     */
    @Field("TenantPassword")
    private String tenantPassword;

    /**
     * 同步状态 0|未同步 1|完成 2|同步中
     */
    @Field("SyncStatus")
    private Integer syncStatus;

    /**
     * 同步时间
     */
    @Field("SyncTime")
    private LocalDateTime syncTime;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 应用类型
     */
    @Field("AppType")
    private Integer appType;

    /**
     * 机器人类型
     */
    @Field("RobotType")
    private Integer robotType;

    /**
     * 创建人id
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 更新者id
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 更新者
     */
    @Field("Updator")
    private String updator;

    /**
     * 更新日期
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 账号状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 删除状态
     */
    @Field("IsDel")
    private Boolean isDel;
}