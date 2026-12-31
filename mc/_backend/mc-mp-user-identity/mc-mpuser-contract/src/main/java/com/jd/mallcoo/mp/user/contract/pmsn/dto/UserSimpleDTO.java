package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 后台用户简单实体
 */
@Data
public class UserSimpleDTO {
    /**
     * 账号ID
     */
    private long id;
    /**
     * 登录名
     */
    private String name;
    /**
     * 昵称，显示名称
     */
    private String nickName;
    /**
     * 真实姓名
     */
    private String realName;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 城市
     */
    private String city;
    /**
     * 公司
     */
    private String company;
    /**
     * 头像
     */
    private String avatar;
    /**
     * 电子邮箱
     */
    private String email;
    /**
     * 身份类别，1：内部用户，2：商场用户，3：商户用户，4：多商场用户，5：连锁商户用户，6：运营用户，7：供应商用户，8：集团用户
     */
    private Integer userType;
    /**
     * 身份类别描述
     */
    private String userTypeDesc;
    /**
     * 角色列表
     */
    private List<Long> roleIdList;
    /**
     * 角色名称，以逗号分隔
     */
    private String roleName;
    /**
     * 关联商场ID
     */
    private List<Long> mallIdList;
    /**
     * 关联商场(CMS中使用)
     */
    private String mallName;
    /**
     * 用户付费类型
     */
    private Integer payType;
    /**
     * 状态,1:正常，0：未启用，-1：禁用
     */
    private Integer status;
    /**
     * 状态,1:正常，0：未启用，-1：禁用
     */
    private String statusDesc;
    /**
     * 特殊标记  1=创建账号  2=批量开户
     */
    private Integer flag;
    /**
     * 关联商户ID,逗号分隔
     */
    private List<Long> shopIdList;
    /**
     * 商户名称
     */
    private String shopName;
    /**
     * 集团商场ID
     */
    private List<Long> groupIdList;
    /**
     * 组织ID
     */
    private List<Long> orgIdList;
    /**
     * 组织名称
     */
    private String orgName;
    /**
     * 记录创建人ID
     */
    private long creatorId;
    /**
     * 创建人
     */
    private String creator;
    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 最后登录时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime lastLoginTime;
    /**
     * 最后登录IP
     */
    private String lastLoginIp;
    /**
     * 登录次数
     */
    private int loginCount;
    /**
     * 最后一次修改时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;
    /**
     * 修改人ID
     */
    private long updatorId;
    /**
     * 修改人
     */
    private String updator;
    /**
     * 是否已经激活1:未激活，2:已激活
     */
    private int isActivation;
    /**
     * 修改密码时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime modifyPasswordTime;

    /**
     * 密码
     */
    private String password;

    private boolean canEdit;
    private boolean canDelete;
    private boolean canCopy;
    private boolean canModifyStatus;
    private boolean disPlayQrCode;

    /**
     * 谷歌令牌绑定
     */
    private String googleAuthSecretKey;
}
