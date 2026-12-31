package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 金地集团第三方账号 DTO
 */
@Data
public class JDThirdAccountDTO {

    /**
     * 主键
     */
    @JsonProperty("Id")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 联登中心项目ID
     */
    @JsonProperty("PrjID")
    private Long prjID;

    /**
     * 账号名称
     */
    @JsonProperty("AccountName")
    private String accountName;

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
     * 账户类型
     *
     * <p>枚举类型: AccountType</p>
     * <p>枚举值: 1-集团账号, 2-单商场账号, 4-多商场账号</p>
     */
    @JsonProperty("AccountType")
    private Integer accountType;

    /**
     * 账户类型描述
     */
    @JsonProperty("AccountTypeStr")
    private String accountTypeStr;

    /**
     * 账号状态
     *
     * <p>枚举类型: AccountStatus</p>
     * <p>枚举值: 1-待激活, 2-已激活, -1-激活失败</p>
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 账号状态描述
     */
    @JsonProperty("StatusStr")
    private String statusStr;

    /**
     * 激活失败原因
     */
    @JsonProperty("ActivateFailReason")
    private String activateFailReason;

    /**
     * 所属商场
     */
    @JsonProperty("MallList")
    private List<MallItemDTO> mallList;

    /**
     * 商场名称
     */
    @JsonProperty("MallNames")
    private String mallNames;

    /**
     * 角色
     */
    @JsonProperty("RoleList")
    private List<RoleItemDTO> roleList;

    /**
     * 角色名称
     */
    @JsonProperty("RoleNames")
    private String roleNames;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @JsonProperty("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 是否删除
     */
    @JsonProperty("IsDel")
    private Boolean isDel;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String updator;
}
