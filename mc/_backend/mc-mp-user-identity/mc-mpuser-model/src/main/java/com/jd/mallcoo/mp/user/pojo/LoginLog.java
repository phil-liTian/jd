package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.mongodb.lang.Nullable;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 后台用户登录日志
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 10:22
 */
@Data
@Document(collection = "LoginLog")
public class LoginLog {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * 登录名
     */
    @Field("Name")
    private String name;

    /**
     * 昵称，显示名称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 真实姓名
     */
    @Field("RealName")
    private String realName;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * E-mail
     */
    @Field("Email")
    private String email;

    /**
     * 身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户
     */
    @Field("IdentityType")
    private int userType;

    /**
     * 角色列表
     */
    @Field("RoleIDList")
    private List<Long> roleIdList;

    /**
     * 关联角色名
     */
    @Field("RoleName")
    private String roleName;

    /**
     * 关联商场ID
     */
    @Field("MallIDList")
    private List<Long> mallIdList;

    /**
     * 关联商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 登录时间
     */
    @Nullable
    @Field("LoginTime")
    private LocalDateTime loginTime;

    /**
     * 登录IP
     */
    @Field("LoginIP")
    private String loginIp;

    /**
     * 用户登录系统版本（1：CMS定制版；2：MP标准版）
     */
    @Field("SiteType")
    private int siteType;

    /**
     * 日志类型   0登录  1登出
     */
    @Field("LogType")
    private int logType;
}
