package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.DataPermissionDTO;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

@Data
public class CMSUserDTO {
    @JsonProperty("ID")
    private long id;

    /**
     * 登录名
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 昵称，显示名称
     */
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 真实姓名
     */
    @JsonProperty("RealName")
    private String realName;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 城市
     */
    @JsonProperty("City")
    private String city;

    /**
     * 公司
     */
    @JsonProperty("Company")
    private String company;

    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;

    /**
     * 电子邮箱
     */
    @JsonProperty("Email")
    private String email;

    /**
     * 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
     */
    @JsonProperty("IdentityType")
    private Integer userType;

    /**
     * 用户付费类型(BI使用)
     */
    @JsonProperty("PayType")
    private int payType;

    /**
     * 角色列表
     */
    @JsonProperty("RoleIDList")
    private List<Long> roleIdList;

    /**
     * 角色名称，以逗号分隔
     */
    @JsonProperty("RoleName")
    private String roleName;

    /**
     * 关联商场ID
     */
    @JsonProperty("MallIDList")
    private List<Long> mallIdList;

    /**
     * 关联商场(CMS中使用)
     */
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 状态,1:正常，0：未启用，-1：禁用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 关联商户ID,逗号分隔
     */
    @JsonProperty("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 关联商家(CMS中使用)
     */
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 集团商场ID
     */
    @JsonProperty("GroupIDList")
    private List<Long> groupIdList;

    /**
     * 子集团商场ID
     */
    @JsonProperty("SubGroupIDList")
    private List<Long> subGroupIDList;
    /**
     * 所选组织ID
     */
    @JsonProperty("OrgIDList")
    private List<Long> orgIdList;

    /**
     * 记录创建人ID
     */
    @JsonProperty("CreatorID")
    private long creatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 创建时间
     */
    @JsonProperty("Createtime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 最后登录时间
     */
    @JsonProperty("LastLoginTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime lastLoginTime;

    /**
     * 最后登录IP
     */
    @JsonProperty("LastLoginIP")
    private String lastLoginIP;

    /**
     * 登录次数
     */
    @JsonProperty("LoginCount")
    private int loginCount;

    /**
     * 快捷功能
     */
    @JsonProperty("Shortcuts")
    private List<String> shortcuts;

    /**
     * 快捷功能Url地址
     */
    @JsonProperty("ShortcutsUrl")
    private List<String> shortcutsUrl;

    /**
     * 打开评论列表的最新一次时间
     */
    @JsonProperty("OpenCommentListTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime openCommentListTime;

    /**
     * 公众号内的身份标识
     */
    @JsonProperty("WeiXinOpenID")
    private String weiXinOpenID;

    /**
     * 微信用户通用身份标识
     */
    @JsonProperty("WeiXinUnionID")
    private String WeiXinUnionID;

    /**
     * 微信小程序身份标识
     */
    @JsonProperty("WeiXinLiteOpenID")
    private String weiXinLiteOpenID;

    /**
     * 是否是超级管理员
     */
    @JsonProperty("IsSupperAdmin")
    private boolean supperAdmin;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 用户登录系统版本（1：CMS定制版；2：MP标准版）
     */
    @JsonProperty("SiteType")
    private int SiteType;

    /**
     * 用户新增时传入值(仅限新增时使用)
     */
    @JsonProperty("UserAddPassword")
    private String UserAddPassword;

    /**
     * 是否已经激活1:未激活，2:已激活
     */
    @JsonProperty("IsActivation")
    private int activation;

    /**
     * 用户认证来源  0：猫酷创建  1.第三方认证
     */
    @JsonProperty("AuthType")
    private int authType;

    /**
     * 特殊标记  1=创建账号  2=批量开户  3=弱口令
     */
    @JsonProperty("Flag")
    private Integer flag;
    /**
     * 联登编号
     */
    @JsonProperty("AuthID")
    public String authId;
    /**
     * 修改密码时间
     */
    @JsonProperty("ModifyPasswordTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime modifyPasswordTime;

    /**
     * 用户数据权限
     */
    @JsonProperty("DataPermission")
    private DataPermissionDTO dataPermission;

    @JsonProperty("CdpMallIdList")
    private List<Long> cdpMallIdList;


    @JsonProperty("CdpGroupIDList")
    private List<Long> cdpGroupIDList;

    @JsonProperty("CdpOrgIdList")
    private List<Long> cdpOrgIdList;
}
