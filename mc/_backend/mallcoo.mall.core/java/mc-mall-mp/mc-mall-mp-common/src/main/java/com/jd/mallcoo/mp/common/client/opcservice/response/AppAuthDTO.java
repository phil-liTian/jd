package com.jd.mallcoo.mp.common.client.opcservice.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;
import java.util.List;

/**
 * AppAuthDTO
 */
@Data
@Accessors(chain = true)
public class AppAuthDTO {

    /** ISV Account */
    private String iSVAccount;

    /** ISV App ID */
    private String iSVAppID;

    /** Auth App Id */
    private String authAppId;

    /** Auth PID */
    private String authPID;

    /** Ali Mall ID */
    private String aliMallID;

    /** Ali Mall Name */
    private String aliMallName;

    /** T Mall ID */
    private String tMallID;

    /** T Mall Name */
    private String tMallName;

    /** Alipay Publick Key */
    private String alipayPublickKey;

    /** Auth App Encrypt Key */
    private String authAppEncryptKey;

    /** App Auth Token */
    private String appAuthToken;

    /** App Refresh Token */
    private String appRefreshToken;

    /** Expires In */
    private Long expiresIn;

    /** Re Expires In */
    private Long reExpiresIn;

    /** Plat Form */
    private Integer platForm;

    /** App Type */
    private Integer appType;

    /** App Type Name */
    private String appTypeName;

    /** App Types */
    private List<Integer> appTypes;

    /** App Type Names */
    private String appTypeNames;

    /** Remark */
    private String remark;

    /** ID */
    private Long iD;

    /** Mall ID */
    private Long mallID;

    /** Mall Infos */
    private List<Integer> mallInfos;

    /** Actived */
    private Boolean actived;

    /** Status */
    private Integer status;

    /** Create Time */
    private LocalDateTime createTime;

    /** Creator ID */
    private Long creatorID;

    /** Creator */
    private String creator;

    /** Update Time */
    private LocalDateTime updateTime;

    /** Updator ID */
    private Long updatorID;

    /** Updator */
    private String updator;

}