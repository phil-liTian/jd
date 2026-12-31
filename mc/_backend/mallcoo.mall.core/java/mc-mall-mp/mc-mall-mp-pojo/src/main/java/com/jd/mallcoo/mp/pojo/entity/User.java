package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户
 */
@Data
@Document(collection = "User")
public class User implements IEntity<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;



    /**
     * 平台版本 1：标准版，项目版
     */
    @Field("PlatForm")
    private Integer platForm = 1;

    /**
     * 用户Token
     */
    @Field("Token")
    private String token;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;

    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 项目类型
     */
    @Field("ProjectType")
    private Long projectType;

    /**
     * 猫酷账号
     */
    @Field("MallcooNo")
    private Long mallcooNo;

    /**
     * 密码
     */
    @Field("Pwd")
    private String pwd;

    /**
     * 手机（登录账号）
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 最后登录的ip
     */
    @Field("IP")
    private String ip;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 更新时间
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

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后登录时间
     */
    @Field("LastLoginTime")
    private LocalDateTime lastLoginTime;

    /**
     * 手机认证状态
     */
    @Field("MobileVerStatus")
    private Integer mobileVerStatus;

    /**
     * 登录次数
     */
    @Field("LoginCount")
    private Long loginCount;

    /**
     * 项目版来源UID
     */
    @Field("PPUID")
    private Long ppuid;

    /**
     * 邀请人UID
     */
    @Field("InvitedUID")
    private Long invitedUID;

    /**
     * 设备来源
     */
    @Field("DataSource")
    private Integer dataSource;

    /**
     * 业务来源ID{开放平台：1}
     */
    @Field("BusinessSourceID")
    private Integer businessSourceID;

    /**
     * 业务来源自定义数据
     */
    @Field("BusinessSourceData")
    private String businessSourceData;

    /**
     * BI同步数据时间
     */
    @Field("BISyncTime")
    private LocalDateTime biSyncTime;

    /**
     * 是否是用户自行注销
     */
    @Field("IsUserLoginOff")
    private Boolean isUserLoginOff;

    /**
     * 注销时间
     */
    @Field("LoginOffTime")
    private LocalDateTime loginOffTime;

    /**
     * 是否注销(2021-11-8 与会员表统一使用)
     */
    @Field("IsLoginOff")
    private Boolean isLoginOff;

    /**
     * LogicID
     */
    @Field("LogicID")
    private Long logicID;

    public User() {
        this.platForm = 1;
        this.status = Status.Normal.getCode();
        this.updateTime = LocalDateTime.now();
        this.createTime = LocalDateTime.now();
        this.biSyncTime = LocalDateTime.now();
        this.mobile = "";
    }
}
