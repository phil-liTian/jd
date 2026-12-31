package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 用户认证配置
 *
 * @author damon
 * @date 2020-08-12
 */
@Data
@Document(collection = "AuthConfig")
public class AuthConfig extends EntityBase {

    /**
     * 集团id
     */
    @Field("GroupID")
    private long groupId;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 配置枚举
     */
    @Field("AuthOrgType")
    private int authOrgType;
    /**
     * 是否指定用户
     */
    @Field("HasAppointUser")
    private Integer hasAppointUser;
    /**
     * 指定的用户账号列表
     */
    @Field("AppointUserName")
    private String appointUserName;
    /**
     * 是否开启二次验证
     */
    @Field("IsAuth")
    private Boolean auth;

    /**
     * 二次验证类型
     */
    @Field("AuthType")
    private Integer authType;

    /**
     * 是否开启闲置登出
     */
    @Field("IsAutoLogOut")
    private boolean autoLogout;

    /**
     * 闲置登出时间（单位分钟）
     */
    @Field("AutoLogOutMinute")
    private Integer autoLogoutMinute;

    /**
     * 是否开启强制修改密码
     */
    @Field("IsForceModifyPassword")
    private boolean forceModifyPassword;

    /**
     * 修改密码有效天数【大于0】
     */
    @Field("ModifyValidDays")
    private Integer modifyValidDays;

    /**
     * 记录创建时间
     */
    @Field("Createtime")
    private LocalDateTime createTime;
}

