package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 用户认证配置
 *
 * @author mallcoo
 */
@Data
@Document(collection = "AuthConfig")
public class AuthConfig implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupId;

    /**
     * 集团类型
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallId;

    /**
     * 商场名
     */
    @Field("MallName")
    private String mallName;

    /**
     * 配置用户类型  1 集团商场用户  2 单商场用户  3 单商户用户
     */
    @Field("AuthOrgType")
    private Integer authOrgType;

    /**
     * 是否开启二次验证
     */
    @Field("IsAuth")
    private Boolean isAuth;

    /**
     * 是否开启闲置登出
     */
    @Field("IsAutoLogOut")
    private Boolean isAutoLogOut;

    /**
     * 闲置登出时间（单位分钟）
     */
    @Field("AutoLogOutMinute")
    private Integer autoLogOutMinute;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}
