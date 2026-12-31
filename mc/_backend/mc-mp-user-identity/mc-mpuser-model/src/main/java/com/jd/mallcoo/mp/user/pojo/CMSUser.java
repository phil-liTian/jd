package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.mongodb.lang.Nullable;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 用户实体
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 9:59
 */
@Data
@Document(collection = "CMSUser")
public class CMSUser {
    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

    /**
     * 登录名
     */
    @Field("Name")
    private String name;

    /**
     * 密码
     */
    @Field("Password")
    private String password;
    /**
     * 密码历史
     */
    @Field("PasswordHistory")
    private List<String> passwordHistory;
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
     * 城市
     */
    @Field("City")
    private String city;

    /**
     * 公司
     */
    @Field("Company")
    private String company;

    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;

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
     * 角色名称，以逗号分隔(老版本冗余字段  新版本不使用)
     */
    @Field("RoleName")
    private String roleName;

    /**
     * 关联商场ID
     */
    @Field("MallIDList")
    private List<Long> mallIdList;

    /**
     * 商场名称,逗号分隔(老版本冗余字段  新版本不使用)
     */
    @Field("MallName")
    private String mallName;

    /**
     * 关联商户ID,逗号分隔
     */
    @Field("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 商户名称,逗号分隔(老版本冗余字段  新版本不使用)
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 集团商场ID
     */
    @Field("GroupIDList")
    private List<Long> groupIdList;


    /**
     * 组织架构ID集合
     */
    @Field("OrgIDList")
    private List<Long> orgIdList;

    /**
     * 组织名称
     */
    @Field("OrgName")
    private String orgName;

    /**
     * 子集团商场ID
     */
    @Field("SubGroupIDList")
    private List<Long> subGroupIdList;

    /**
     * 最后登录时间
     */
    @Nullable
    @Field("LastLoginTime")
    private LocalDateTime lastLoginTime;

    /**
     * 最后登录IP
     */
    @Field("LastLoginIP")
    private String lastLoginIp;

    /**
     * 登录次数
     */
    @Field("LoginCount")
    private int loginCount;

    /**
     * 快捷功能
     */
    @Field("Shortcuts")
    private List<String> shortcuts;

    /**
     * 快捷功能Url地址
     */
    @Field("ShortcutsUrl")
    private List<String> shortcutsUrl;

    /**
     * 打开评论列表的最新一次时间
     */
    @Field("OpenCommentListTime")
    private LocalDateTime openCommentListTime;

    /**
     * 公众号内的身份标识
     */
    @Field("WeiXinOpenID")
    private String weiXinOpenId;

    /**
     * 微信用户通用身份标识
     */
    @Field("WeiXinUnionID")
    private String weiXinUnionId;

    /**
     * 微信小程序身份标识
     */
    @Field("WeiXinLiteOpenID")
    private String weiXinLiteOpenId;

    /**
     * 用户付费类型
     */
    @Field("PayType")
    private int payType;

    /**
     * 用户登录系统版本（1：CMS定制版；2：MP标准版）
     */
    @Field("SiteType")
    private int siteType;

    /**
     * E-mail
     */
    @Field("Email")
    private String email;

    /**
     * 是否已经激活1:未激活，2:已激活
     */
    @Field("IsActivation")
    private int isActivation;

    /**
     * 用户认证来源  0：猫酷创建  1.第三方认证
     */
    @Field("AuthType")
    private int authType;
    /**
     * 联登编号
     */
    @Field("AuthID")
    public String authId;
    /**
     * 谷歌令牌绑定
     */
    @Field("GoogleAuthSecretKey")
    private String googleAuthSecretKey;

    /**
     * 修改密码时间
     */
    @Nullable
    @Field("ModifyPasswordTime")
    private LocalDateTime modifyPasswordTime;
    /**
     * 记录创建者id
     */
    @Field("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("Createtime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 数据状态
     */
    @Field("Status")
    private int status;

    /**
     * 特殊标记  1=创建账号  2=批量开户  3=弱口令
     */
    @Field("Flag")
    private Integer flag;

    /**
     * 第三方系统用户id
     */
    @Field("ThirdUserId")
    private String thirdUserId;

    /**
     * 后台用户构造函数
     */
    public CMSUser() {
        createTime = LocalDateTime.now();
        loginCount = 0;
        status = 1;
        mallIdList = new ArrayList<>();
        groupIdList = new ArrayList<>();
        subGroupIdList = new ArrayList<>();
        shopIDList = new ArrayList<>();
        roleIdList = new ArrayList<>();
        shortcuts = new ArrayList<>();
        shortcutsUrl = new ArrayList<>();
        openCommentListTime = LocalDateTime.now().plusDays(-1);
//        lastLoginTime = LocalDateTime.now();
        payType = 0;
        siteType = 1;
        authType = 0;
        flag = 1;
        passwordHistory = new ArrayList<>();
    }
}
