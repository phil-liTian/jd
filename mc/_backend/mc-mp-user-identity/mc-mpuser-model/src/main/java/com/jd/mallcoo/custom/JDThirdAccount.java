package com.jd.mallcoo.custom;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 金地集团第三方账号
 */
@Data
@Document(collection = "JDThirdAccount")
public class JDThirdAccount {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 联登中心项目ID
     */
    @Field("PrjID")
    private long prjID;

    /**
     * 账号名称
     */
    @Field("AccountName")
    private String accountName;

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
     * 账户类型
     *
     * <p>枚举类型: AccountType</p>
     * <p>枚举值: 1-集团账号, 2-单商场账号, 4-多商场账号</p>
     */
    @Field("AccountType")
    private Integer accountType = 2;

    /**
     * 账户类型描述
     */
    @Transient
    private String accountTypeStr;

    /**
     * 账号状态
     *
     * <p>枚举类型: AccountStatus</p>
     * <p>枚举值: 1-待激活, 2-已激活, -1-激活失败</p>
     */
    @Field("Status")
    private Integer status = 1;

    /**
     * 账号状态描述
     */
    @Transient
    private String statusStr;

    /**
     * 激活失败原因
     */
    @Field("ActivateFailReason")
    private String activateFailReason;

    /**
     * 所属商场
     */
    @Field("MallList")
    private List<MallItem> mallList;

    /**
     * 商场名称
     */
    @Field("MallNames")
    private String mallNames;

    /**
     * 角色
     */
    @Field("RoleList")
    private List<RoleItem> roleList;

    /**
     * 角色名称
     */
    @Field("RoleNames")
    private String roleNames;

    /**
     * 商场名称（继承字段）
     */
    @Field("MallName")
    private String mallName;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private boolean isDel;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;
}
